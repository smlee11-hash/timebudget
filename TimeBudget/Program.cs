using System.Text.Json;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Forms;
using TimeBudget.Repositories;
using TimeBudget.Service;

namespace TimeBudget;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        (CalendarService? calendarService,
         DailyAllocationService? dailyAllocationService,
         AvailabilityService? availabilityService,
         ScheduleService? scheduleService,
         FixedScheduleService? fixedScheduleService,
         CategoryService? categoryService,
         ScheduleAllocationService? scheduleAllocationService) =
            TryCreateMainServices();

        Application.Run(new MainForm(
            calendarService,
            dailyAllocationService,
            availabilityService,
            scheduleService,
            fixedScheduleService,
            categoryService,
            scheduleAllocationService));
    }

    /// <summary>
    /// DB 설정이 준비된 실행 환경에서는 MainForm에 필요한 Service를 한 번에 조립합니다.
    /// 같은 Repository 객체를 여러 Service가 함께 사용해 중복 생성을 줄입니다.
    /// 화면 시안만 확인하는 환경에 설정 파일이 없으면 기존 빈 화면으로 계속 실행합니다.
    /// </summary>
    private static (
        CalendarService? CalendarService,
        DailyAllocationService? DailyAllocationService,
        AvailabilityService? AvailabilityService,
        ScheduleService? ScheduleService,
        FixedScheduleService? FixedScheduleService,
        CategoryService? CategoryService,
        ScheduleAllocationService? ScheduleAllocationService)
        TryCreateMainServices()
    {
        try
        {
            MySqlConnectionFactory connectionFactory = new();
            LocalUserContext currentUserContext = new();

            DailyAllocationRepository dailyAllocationRepository =
                new(connectionFactory, currentUserContext);
            FixedScheduleRepository fixedScheduleRepository =
                new(connectionFactory, currentUserContext);
            ScheduleRepository scheduleRepository =
                new(connectionFactory, currentUserContext);
            CategoryRepository categoryRepository =
                new(connectionFactory, currentUserContext);
            PlannerSettingsRepository plannerSettingsRepository =
                new(connectionFactory, currentUserContext);
            ExcludedDateRepository excludedDateRepository =
                new(connectionFactory, currentUserContext);

            CalendarService calendarService = new(
                dailyAllocationRepository,
                fixedScheduleRepository,
                scheduleRepository,
                categoryRepository,
                plannerSettingsRepository,
                excludedDateRepository);
            DailyAllocationService dailyAllocationService = new(
                dailyAllocationRepository,
                scheduleRepository);
            AvailabilityService availabilityService = new(
                plannerSettingsRepository,
                excludedDateRepository);
            ScheduleService scheduleService = new(
                scheduleRepository,
                categoryRepository);
            FixedScheduleService fixedScheduleService = new(
                fixedScheduleRepository,
                categoryRepository);
            CategoryService categoryService = new(categoryRepository);
            ScheduleAllocationService scheduleAllocationService = new(
                scheduleRepository,
                dailyAllocationRepository,
                fixedScheduleRepository,
                plannerSettingsRepository,
                excludedDateRepository,
                categoryRepository,
                new ScheduleAllocationCalculator());

            return (
                calendarService,
                dailyAllocationService,
                availabilityService,
                scheduleService,
                fixedScheduleService,
                categoryService,
                scheduleAllocationService);
        }
        catch (IOException)
        {
            return (null, null, null, null, null, null, null);
        }
        catch (JsonException)
        {
            return (null, null, null, null, null, null, null);
        }
        catch (InvalidOperationException)
        {
            return (null, null, null, null, null, null, null);
        }
        catch (KeyNotFoundException)
        {
            return (null, null, null, null, null, null, null);
        }
    }
}

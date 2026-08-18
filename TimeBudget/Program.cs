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
        Application.Run(new MainForm(TryCreateCalendarService()));
    }

    /// <summary>
    /// DB 설정이 준비된 실행 환경에서는 오늘 일정 조회 Service를 조립합니다.
    /// 화면 시안만 확인하는 환경에 설정 파일이 없으면 기존 빈 화면으로 계속 실행합니다.
    /// </summary>
    private static CalendarService? TryCreateCalendarService()
    {
        try
        {
            MySqlConnectionFactory connectionFactory = new();
            LocalUserContext currentUserContext = new();

            return new CalendarService(
                new DailyAllocationRepository(connectionFactory, currentUserContext),
                new FixedScheduleRepository(connectionFactory, currentUserContext),
                new ScheduleRepository(connectionFactory, currentUserContext),
                new CategoryRepository(connectionFactory, currentUserContext),
                new PlannerSettingsRepository(connectionFactory, currentUserContext),
                new ExcludedDateRepository(connectionFactory, currentUserContext));
        }
        catch (IOException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
        catch (KeyNotFoundException)
        {
            return null;
        }
    }
}

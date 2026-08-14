using TimeBudget.Dtos;
using TimeBudget.Repositories;
using TimeBudget.Models;

namespace TimeBudget.Service;

/// <summary>
/// AvailabilityForm에서 함께 편집하는 평일·주말 가용시간과 제외 날짜를 담당합니다.
/// PlannerSettingsService와 ExcludedDateService로 나누지 않고 한 화면 기능으로 묶습니다.
/// </summary>
public sealed class AvailabilityService
{
    private readonly PlannerSettingsRepository _plannerSettingsRepository;
    private readonly ExcludedDateRepository _excludedDateRepository;

    /// <summary>가용시간 설정과 제외 날짜 Repository를 전달받아 보관합니다.</summary>
    public AvailabilityService(
        PlannerSettingsRepository plannerSettingsRepository,
        ExcludedDateRepository excludedDateRepository)
    {
        _plannerSettingsRepository = plannerSettingsRepository;
        _excludedDateRepository = excludedDateRepository;
    }

    /// <summary>
    /// AvailabilityForm에 채울 현재 가용시간과 제외 날짜를 가져옵니다.
    /// 구현할 때 두 Repository의 결과를 SaveAvailabilityRequest 한 객체로 조합합니다.
    /// </summary>
    /// <returns>현재 설정과 제외 날짜가 담긴 DTO입니다.</returns>
    public async Task<SaveAvailabilityRequest> GetAsync()
    {
        Task<PlannerSettings> settingsTask = _plannerSettingsRepository.GetOrCreateDefaultAsync();

        Task<List<ExcludedDate>> excludedDatesTask = _excludedDateRepository.GetAllAsync();

        await Task.WhenAll(settingsTask, excludedDatesTask);

        PlannerSettings settings = await settingsTask;
        List<ExcludedDate> excludeDates = await excludedDatesTask;

        return new SaveAvailabilityRequest
        {
            WeekdayEnabled = settings.WeekdayEnabled,
            WeekdayStartTime = settings.WeekdayStartTime,
            WeekdayEndTime = settings.WeekdayEndTime,
            WeekendEnabled = settings.WeekendEnabled,
            WeekendStartTime = settings.WeekendStartTime,
            WeekendEndTime = settings.WeekendEndTime,
            AllocationUnitMinutes = settings.AllocationUnitMinutes,
            ExcludedDates = excludeDates.Select(excludedDate => excludedDate.Date.Date)
            .Distinct()
            .OrderBy(date => date)
            .ToList()
        };
    }

    /// <summary>
    /// AvailabilityForm에서 누른 한 번의 적용 요청을 저장합니다.
    /// 시간 순서, 30분 단위와 제외 날짜 중복을 검사해야 합니다.
    /// 두 테이블을 반드시 함께 저장하기로 확정하면 Repository의 통합 Transaction 메서드가 선행되어야 합니다.
    /// </summary>
    /// <param name="request">가용시간과 제외 날짜가 담긴 DTO입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공입니다.</returns>
    public async Task SaveAsync(SaveAvailabilityRequest request)
    {
        ValidateRequest(request);

        PlannerSettings settings = new()
        {
            WeekdayEnabled = request.WeekdayEnabled,
            WeekdayStartTime = request.WeekdayStartTime,
            WeekdayEndTime = request.WeekdayEndTime,
            WeekendEnabled = request.WeekendEnabled,
            WeekendStartTime = request.WeekendStartTime,
            WeekendEndTime = request.WeekendEndTime,
            AllocationUnitMinutes = request.AllocationUnitMinutes
        };

        List<DateTime> excludedDates = request.ExcludedDates
            .Select(date => date.Date)
            .ToList();

        await _plannerSettingsRepository.UpsertAsync(settings);

        await _excludedDateRepository.ReplaceAllAsync(excludedDates);
    }

    //private NotImplementedException CreateNotImplementedException(string methodName)
    //{
    //    _ = _plannerSettingsRepository;
    //    _ = _excludedDateRepository;
    //    return new NotImplementedException($"AvailabilityService.{methodName} 기능은 Service 담당자가 구현해야 합니다.");
    //}

    private static void ValidateRequest(SaveAvailabilityRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.ExcludedDates);

        if (!request.WeekdayEnabled && !request.WeekendEnabled)
        {
            throw new ArgumentException(
                "평일 또는 주말 중 하나는 가용시간으로 설정해야 합니다.", nameof(request));
        }

        ValidateTimeRange(
            request.WeekdayEnabled,
            request.WeekdayStartTime,
            request.WeekdayEndTime, "평일");

        ValidateTimeRange(
            request.WeekendEnabled,
            request.WeekendStartTime,
            request.WeekendEndTime, "주말");

        if (request.AllocationUnitMinutes != 30)
        {
            throw new ArgumentException("자동배치 단위는 30분이어야 합니다.", nameof(request));
        }

        bool hasDuplicateDate = request.ExcludedDates
            .Select(date => date.Date)
            .GroupBy(date => date)
            .Any(group => group.Count() > 1);

        if (hasDuplicateDate)
        {
            throw new ArgumentException("제외 날짜는 중복해서 선택할 수 없습니다.", nameof(request));
        }
    }

    private static void ValidateTimeRange(
        bool enabled, TimeSpan startTime, TimeSpan endTime, string dayType)
    {
        if (!enabled)
        {
            return;
        }

        if (!IsThirtyMinuteTime(startTime)
            || !IsThirtyMinuteTime(endTime))
        {
            throw new ArgumentException(
                $"{dayType} 가용시간은 30분 단위로 입력해야 합니다.");
        }

        if(endTime <= startTime)
        {
            throw new ArgumentException(
                $"{dayType} 종료 시간은 시작 시간보다 높아야 합니다.");
        }
    }

    private static bool IsThirtyMinuteTime(TimeSpan time)
    {
        return time >= TimeSpan.Zero
             && time < TimeSpan.FromDays(1)
             && time.Seconds == 0
             && time.Milliseconds == 0
             && time.Minutes % 30 == 0;
    }
}

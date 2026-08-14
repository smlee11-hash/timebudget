using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Repositories;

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
    /// </summary>
    /// <returns>현재 설정과 제외 날짜가 담긴 DTO입니다.</returns>
    public async Task<SaveAvailabilityRequest> GetAsync()
    {
        PlannerSettings settings =
            await _plannerSettingsRepository.GetOrCreateDefaultAsync();

        List<ExcludedDate> excludedDates =
            await _excludedDateRepository.GetAllAsync();

        return new SaveAvailabilityRequest
        {
            WeekdayEnabled = settings.WeekdayEnabled,
            WeekdayStartTime = settings.WeekdayStartTime,
            WeekdayEndTime = settings.WeekdayEndTime,
            WeekendEnabled = settings.WeekendEnabled,
            WeekendStartTime = settings.WeekendStartTime,
            WeekendEndTime = settings.WeekendEndTime,
            AllocationUnitMinutes = settings.AllocationUnitMinutes,
            ExcludedDates = excludedDates
                .Select(excludedDate => excludedDate.Date.Date)
                .Distinct()
                .OrderBy(date => date)
                .ToList()
        };
    }

    /// <summary>
    /// AvailabilityForm에서 누른 한 번의 적용 요청을 저장합니다.
    /// 통합 Transaction Repository와 자동배치 재계산 흐름이 준비된 뒤 구현합니다.
    /// </summary>
    /// <param name="request">가용시간과 제외 날짜가 담긴 DTO입니다.</param>
    public Task SaveAsync(SaveAvailabilityRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        throw CreateNotImplementedException(nameof(SaveAsync));
    }

    private NotImplementedException CreateNotImplementedException(string methodName)
    {
        _ = _plannerSettingsRepository;
        _ = _excludedDateRepository;

        return new NotImplementedException(
            $"AvailabilityService.{methodName}은 통합 Transaction Repository와 "
            + "자동배치 재계산 흐름이 준비된 뒤 구현해야 합니다.");
    }
}
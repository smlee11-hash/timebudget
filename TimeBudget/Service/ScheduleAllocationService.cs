using TimeBudget.Dtos;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 자동배치에 필요한 DB 자료를 모아 Calculator에 전달하고 미리보기와 저장 흐름을 조정합니다.
/// 실제 날짜별 시간 계산은 ScheduleAllocationCalculator가 담당합니다.
/// </summary>
public sealed class ScheduleAllocationService
{
    private readonly ScheduleRepository _scheduleRepository;
    private readonly DailyAllocationRepository _dailyAllocationRepository;
    private readonly FixedScheduleRepository _fixedScheduleRepository;
    private readonly PlannerSettingsRepository _plannerSettingsRepository;
    private readonly ExcludedDateRepository _excludedDateRepository;
    private readonly ScheduleAllocationCalculator _calculator;

    /// <summary>자동배치 조회·저장 Repository와 순수 계산 클래스를 전달받아 보관합니다.</summary>
    public ScheduleAllocationService(
        ScheduleRepository scheduleRepository,
        DailyAllocationRepository dailyAllocationRepository,
        FixedScheduleRepository fixedScheduleRepository,
        PlannerSettingsRepository plannerSettingsRepository,
        ExcludedDateRepository excludedDateRepository,
        ScheduleAllocationCalculator calculator)
    {
        _scheduleRepository = scheduleRepository;
        _dailyAllocationRepository = dailyAllocationRepository;
        _fixedScheduleRepository = fixedScheduleRepository;
        _plannerSettingsRepository = plannerSettingsRepository;
        _excludedDateRepository = excludedDateRepository;
        _calculator = calculator;
    }

    /// <summary>
    /// 지정한 범위의 자동배치 결과를 계산하되 DB에는 저장하지 않습니다.
    /// 구현할 때 필요한 Schedule, 설정, 고정 일정, 제외 날짜와 보존 배정을 조회해 Calculator에 전달합니다.
    /// </summary>
    /// <param name="recalculationBoundary">기존 예정 결과를 다시 계산하기 시작할 기준 시각입니다.</param>
    /// <param name="throughDate">계산할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>화면에서 먼저 확인할 자동배치 미리보기입니다.</returns>
    public Task<AutoSchedulePreview> PreviewAsync(
        DateTime recalculationBoundary,
        DateTime throughDate)
    {
        throw CreateNotImplementedException(nameof(PreviewAsync));
    }

    /// <summary>
    /// 사용자가 확인한 자동배치 미리보기를 DB에 저장합니다.
    /// 구현할 때 미리보기 항목을 DailyAllocation로 변환하고
    /// DailyAllocationRepository.ReplaceFuturePlannedAsync()로 미래 예정 결과를 한 번에 교체합니다.
    /// </summary>
    /// <param name="preview">사용자가 확인한 자동배치 미리보기입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공입니다.</returns>
    public Task SaveAsync(AutoSchedulePreview preview)
    {
        throw CreateNotImplementedException(nameof(SaveAsync));
    }

    private NotImplementedException CreateNotImplementedException(string methodName)
    {
        _ = _scheduleRepository;
        _ = _dailyAllocationRepository;
        _ = _fixedScheduleRepository;
        _ = _plannerSettingsRepository;
        _ = _excludedDateRepository;
        _ = _calculator;
        return new NotImplementedException($"ScheduleAllocationService.{methodName} 기능은 Service 담당자가 구현해야 합니다.");
    }
}

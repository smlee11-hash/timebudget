using TimeBudget.Dtos;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 달력과 오늘 일정 화면에 필요한 여러 테이블의 값을 화면용 DTO로 조합합니다.
/// 저장 기능은 담당하지 않으며 조회 결과를 합치고 정렬하는 역할만 수행합니다.
/// </summary>
public sealed class CalendarService
{
    private readonly DailyAllocationRepository _dailyAllocationRepository;
    private readonly FixedScheduleRepository _fixedScheduleRepository;
    private readonly ScheduleRepository _scheduleRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly PlannerSettingsRepository _plannerSettingsRepository;

    /// <summary>달력과 오늘 일정 조합에 필요한 Repository를 전달받아 보관합니다.</summary>
    public CalendarService(
        DailyAllocationRepository dailyAllocationRepository,
        FixedScheduleRepository fixedScheduleRepository,
        ScheduleRepository scheduleRepository,
        CategoryRepository categoryRepository,
        PlannerSettingsRepository plannerSettingsRepository)
    {
        _dailyAllocationRepository = dailyAllocationRepository;
        _fixedScheduleRepository = fixedScheduleRepository;
        _scheduleRepository = scheduleRepository;
        _categoryRepository = categoryRepository;
        _plannerSettingsRepository = plannerSettingsRepository;
    }

    /// <summary>
    /// 선택한 날짜의 고정 일정과 자동배치 결과를 달력 표시용 목록으로 가져옵니다.
    /// 구현할 때 두 종류를 CalendarEntry로 변환하고 시작 시각 순서로 정렬합니다.
    /// </summary>
    /// <param name="date">조회할 날짜이며 시간 부분은 사용하지 않습니다.</param>
    /// <returns>해당 날짜의 CalendarEntry 목록입니다.</returns>
    public Task<List<CalendarEntry>> GetByDateAsync(DateTime date)
    {
        throw CreateNotImplementedException(nameof(GetByDateAsync));
    }

    /// <summary>
    /// 월간 달력 등에 표시할 기간 내 고정 일정과 자동배치 결과를 가져옵니다.
    /// fromDate와 throughDate가 포함되는 범위로 조회하고 날짜·시각 순서로 정렬합니다.
    /// </summary>
    /// <param name="fromDate">조회할 첫 날짜입니다.</param>
    /// <param name="throughDate">조회할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>기간 내 CalendarEntry 목록입니다.</returns>
    public Task<List<CalendarEntry>> GetBetweenAsync(
        DateTime fromDate,
        DateTime throughDate)
    {
        throw CreateNotImplementedException(nameof(GetBetweenAsync));
    }

    /// <summary>
    /// TodayScheduleForm의 요약 카드와 시간표를 채울 전체 자료를 가져옵니다.
    /// 자동 일정과 고정 일정을 TodayScheduleItem으로 조합하되 완료 상태는 자동 일정에만 채웁니다.
    /// </summary>
    /// <returns>오늘 날짜의 요약값과 시간순 일정 목록입니다.</returns>
    public Task<TodayScheduleViewData> GetTodayAsync()
    {
        throw CreateNotImplementedException(nameof(GetTodayAsync));
    }

    private NotImplementedException CreateNotImplementedException(string methodName)
    {
        _ = _dailyAllocationRepository;
        _ = _fixedScheduleRepository;
        _ = _scheduleRepository;
        _ = _categoryRepository;
        _ = _plannerSettingsRepository;
        return new NotImplementedException($"CalendarService.{methodName} 기능은 Service 담당자가 구현해야 합니다.");
    }
}

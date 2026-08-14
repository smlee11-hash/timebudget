using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// TodayScheduleForm에서 자동 일정의 완료·부분완료·미완료 결과를 처리합니다.
/// 고정 일정은 이 Service의 처리 대상이 아닙니다.
/// </summary>
public sealed class DailyAllocationService
{
    private readonly DailyAllocationRepository _dailyAllocationRepository;
    private readonly ScheduleRepository _scheduleRepository;

    /// <summary>배정 결과와 자동 일정 원본 Repository를 전달받아 보관합니다.</summary>
    public DailyAllocationService(
        DailyAllocationRepository dailyAllocationRepository,
        ScheduleRepository scheduleRepository)
    {
        _dailyAllocationRepository = dailyAllocationRepository;
        _scheduleRepository = scheduleRepository;
    }

    /// <summary>
    /// 자동배치된 한 구간을 완료 처리합니다.
    /// 현재 배정시간과 Schedule의 실제 남은 작업시간 중 작은 값을 완료시간으로 인정해야 합니다.
    /// </summary>
    /// <param name="allocationId">완료 처리할 daily_allocations.allocation_id입니다.</param>
    /// <returns>처리된 자동 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> CompleteAsync(int allocationId)
    {
        throw CreateNotImplementedException(nameof(CompleteAsync));
    }

    /// <summary>
    /// 자동배치된 한 구간에서 사용자가 입력한 일부 시간만 완료 처리합니다.
    /// completedMinutes는 0보다 크고 현재 구간에서 완료 가능한 최대 시간보다 작아야 합니다.
    /// </summary>
    /// <param name="allocationId">부분완료 처리할 daily_allocations.allocation_id입니다.</param>
    /// <param name="completedMinutes">사용자가 실제 완료한 분 단위 시간입니다.</param>
    /// <returns>처리된 자동 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> CompletePartiallyAsync(
        int allocationId,
        int completedMinutes)
    {
        throw CreateNotImplementedException(nameof(CompletePartiallyAsync));
    }

    /// <summary>
    /// 자동배치된 한 구간을 미완료로 처리하고 완료 인정시간을 0으로 저장합니다.
    /// </summary>
    /// <param name="allocationId">미완료 처리할 daily_allocations.allocation_id입니다.</param>
    /// <returns>처리된 자동 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> MarkIncompleteAsync(int allocationId)
    {
        throw CreateNotImplementedException(nameof(MarkIncompleteAsync));
    }

    /// <summary>
    /// Service 구현 시 완료 상태에 따라 실제 저장할 완료시간을 계산할 private 공통 메서드의 예시 계약입니다.
    /// 현재는 선언하지 않았으며 세 공개 메서드의 중복 코드가 생길 때 추가합니다.
    /// </summary>
    private NotImplementedException CreateNotImplementedException(string methodName)
    {
        _ = _dailyAllocationRepository;
        _ = _scheduleRepository;
        _ = AllocationStatus.Planned;
        return new NotImplementedException($"DailyAllocationService.{methodName} 기능은 Service 담당자가 구현해야 합니다.");
    }
}

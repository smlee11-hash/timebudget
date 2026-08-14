using TimeBudget.Dtos;

namespace TimeBudget.Service;

/// <summary>
/// MySQL과 Form을 사용하지 않고 자동배치 계산만 수행하는 클래스입니다.
/// 같은 입력에는 항상 같은 결과를 반환해야 하며 시간은 분 단위 정수와 30분 단위를 사용합니다.
/// </summary>
public sealed class ScheduleAllocationCalculator
{
    /// <summary>
    /// 가용시간에서 고정 일정·제외 날짜·보존 구간을 빼고 남은 자동 일정을 배치합니다.
    /// 구현할 때 날짜별 가용시간 초과 금지, 마감일, 우선순위와 허용 요일을 지켜야 합니다.
    /// </summary>
    /// <param name="input">Repository 조회 결과와 계산 범위를 모은 입력 DTO입니다.</param>
    /// <returns>DB에 아직 저장하지 않은 자동배치 미리보기입니다.</returns>
    public AutoSchedulePreview Calculate(AllocationCalculationInput input)
    {
        throw new NotImplementedException(
            "ScheduleAllocationCalculator.Calculate 기능은 Service 담당자가 구현해야 합니다.");
    }
}

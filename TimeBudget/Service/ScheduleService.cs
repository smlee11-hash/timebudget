using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 사용자가 입력한 자동 일정의 조회·등록·수정·취소 기능을 담당합니다.
/// 자동배치 시간 계산은 이 클래스가 아니라 ScheduleAllocationService가 담당합니다.
/// </summary>
public sealed class ScheduleService
{
    private readonly ScheduleRepository _scheduleRepository;
    private readonly CategoryRepository _categoryRepository;

    /// <summary>자동 일정과 카테고리 Repository를 전달받아 보관합니다.</summary>
    public ScheduleService(
        ScheduleRepository scheduleRepository,
        CategoryRepository categoryRepository)
    {
        _scheduleRepository = scheduleRepository;
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// 메인 화면에 표시할 자동 일정 목록을 가져옵니다.
    /// 구현할 때 Schedule과 Category를 조합해 ScheduleListItem으로 변환합니다.
    /// </summary>
    /// <param name="searchText">제목 또는 메모 검색어이며 전체 조회는 null입니다.</param>
    /// <returns>화면 표시용 ScheduleListItem 목록입니다.</returns>
    public Task<List<ScheduleListItem>> GetAllAsync(string? searchText = null)
    {
        throw CreateNotImplementedException(nameof(GetAllAsync));
    }

    /// <summary>
    /// 수정 화면에 기존 값을 채우기 위해 자동 일정 한 건을 조회합니다.
    /// 구현할 때 ScheduleRepository.GetByIdAsync()를 호출합니다.
    /// </summary>
    /// <param name="scheduleId">조회할 schedules.schedule_id입니다.</param>
    /// <returns>찾은 Schedule이며 대상이 없으면 null입니다.</returns>
    public Task<Schedule?> GetByIdAsync(int scheduleId)
    {
        throw CreateNotImplementedException(nameof(GetByIdAsync));
    }

    /// <summary>
    /// 자동 일정을 새로 등록합니다.
    /// 제목, 카테고리, 날짜 순서, 예상시간, 우선순위와 허용 요일을 검사한 뒤
    /// CreateScheduleRequest를 Schedule Model로 변환하고 Repository에 전달합니다.
    /// </summary>
    /// <param name="request">ScheduleAddForm에서 만든 자동 일정 입력 DTO입니다.</param>
    /// <returns>DB에서 새로 생성된 schedule_id입니다.</returns>
    public Task<int> AddAsync(CreateScheduleRequest request)
    {
        throw CreateNotImplementedException(nameof(AddAsync));
    }

    /// <summary>
    /// 기존 자동 일정의 입력 정보를 수정합니다.
    /// 구현할 때 기존 완료시간과 상태를 임의로 초기화하지 않고 유지해야 합니다.
    /// </summary>
    /// <param name="scheduleId">수정할 schedules.schedule_id입니다.</param>
    /// <param name="request">수정 화면에서 입력한 값입니다.</param>
    /// <returns>수정된 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> UpdateAsync(int scheduleId, CreateScheduleRequest request)
    {
        throw CreateNotImplementedException(nameof(UpdateAsync));
    }

    /// <summary>
    /// 자동 일정을 실제 삭제하지 않고 CANCELLED 상태로 변경합니다.
    /// 구현할 때 ScheduleRepository.CancelAsync()를 호출합니다.
    /// </summary>
    /// <param name="scheduleId">취소할 schedules.schedule_id입니다.</param>
    /// <returns>취소된 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> CancelAsync(int scheduleId)
    {
        throw CreateNotImplementedException(nameof(CancelAsync));
    }

    private NotImplementedException CreateNotImplementedException(string methodName)
    {
        _ = _scheduleRepository;
        _ = _categoryRepository;
        return new NotImplementedException($"ScheduleService.{methodName} 기능은 Service 담당자가 구현해야 합니다.");
    }
}

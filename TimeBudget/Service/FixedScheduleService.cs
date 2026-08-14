using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 날짜와 시간이 확정된 고정 일정의 조회·등록·수정·취소 기능을 담당합니다.
/// 자동 일정 완료·부분완료·미완료 기능은 이 클래스에 넣지 않습니다.
/// </summary>
public sealed class FixedScheduleService
{
    private readonly FixedScheduleRepository _fixedScheduleRepository;
    private readonly CategoryRepository _categoryRepository;

    /// <summary>고정 일정과 카테고리 Repository를 전달받아 보관합니다.</summary>
    public FixedScheduleService(
        FixedScheduleRepository fixedScheduleRepository,
        CategoryRepository categoryRepository)
    {
        _fixedScheduleRepository = fixedScheduleRepository;
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// 고정 일정 관리 목록을 가져옵니다.
    /// 구현할 때 FixedSchedule과 Category를 FixedScheduleListItem으로 조합합니다.
    /// </summary>
    /// <param name="searchText">제목 또는 메모 검색어이며 전체 조회는 null입니다.</param>
    /// <returns>화면 표시용 FixedScheduleListItem 목록입니다.</returns>
    public Task<List<FixedScheduleListItem>> GetAllAsync(string? searchText = null)
    {
        throw CreateNotImplementedException(nameof(GetAllAsync));
    }

    /// <summary>
    /// 수정 화면에 기존 값을 채우기 위해 고정 일정 한 건을 조회합니다.
    /// 구현할 때 FixedScheduleRepository.GetByIdAsync()를 호출합니다.
    /// </summary>
    /// <param name="fixedScheduleId">조회할 fixed_schedules.fixed_schedule_id입니다.</param>
    /// <returns>찾은 FixedSchedule이며 대상이 없으면 null입니다.</returns>
    public Task<FixedSchedule?> GetByIdAsync(int fixedScheduleId)
    {
        throw CreateNotImplementedException(nameof(GetByIdAsync));
    }

    /// <summary>
    /// 선택한 날짜의 활성 고정 일정 목록을 가져옵니다.
    /// 구현할 때 시작 시각 순서로 정렬하고 카테고리 표시값을 함께 채웁니다.
    /// </summary>
    /// <param name="date">조회할 날짜이며 시간 부분은 사용하지 않습니다.</param>
    /// <returns>해당 날짜의 FixedScheduleListItem 목록입니다.</returns>
    public Task<List<FixedScheduleListItem>> GetByDateAsync(DateTime date)
    {
        throw CreateNotImplementedException(nameof(GetByDateAsync));
    }

    /// <summary>
    /// 고정 일정을 새로 등록합니다.
    /// 제목, 카테고리, 날짜, 시간 순서와 30분 단위를 검사한 뒤 Repository에 전달합니다.
    /// Service의 겹침 검사는 빠른 안내용이며 Repository의 Transaction 검사를 제거하면 안 됩니다.
    /// </summary>
    /// <param name="request">ScheduleAddForm에서 만든 고정 일정 입력 DTO입니다.</param>
    /// <returns>DB에서 새로 생성된 fixed_schedule_id입니다.</returns>
    public Task<int> AddAsync(CreateFixedScheduleRequest request)
    {
        throw CreateNotImplementedException(nameof(AddAsync));
    }

    /// <summary>
    /// 기존 고정 일정을 수정합니다.
    /// 겹침 검사에서는 현재 수정 중인 fixedScheduleId를 제외해야 합니다.
    /// </summary>
    /// <param name="fixedScheduleId">수정할 fixed_schedules.fixed_schedule_id입니다.</param>
    /// <param name="request">수정 화면에서 입력한 값입니다.</param>
    /// <returns>수정된 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> UpdateAsync(
        int fixedScheduleId,
        CreateFixedScheduleRequest request)
    {
        throw CreateNotImplementedException(nameof(UpdateAsync));
    }

    /// <summary>
    /// 고정 일정을 실제 삭제하지 않고 CANCELLED 상태로 변경합니다.
    /// 구현할 때 FixedScheduleRepository.CancelAsync()를 호출합니다.
    /// </summary>
    /// <param name="fixedScheduleId">취소할 fixed_schedules.fixed_schedule_id입니다.</param>
    /// <returns>취소된 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> CancelAsync(int fixedScheduleId)
    {
        throw CreateNotImplementedException(nameof(CancelAsync));
    }

    private NotImplementedException CreateNotImplementedException(string methodName)
    {
        _ = _fixedScheduleRepository;
        _ = _categoryRepository;
        return new NotImplementedException($"FixedScheduleService.{methodName} 기능은 Service 담당자가 구현해야 합니다.");
    }
}

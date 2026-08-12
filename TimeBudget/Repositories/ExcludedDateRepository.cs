using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// excluded_dates 테이블의 자동배치 제외 날짜를 담당하는 담당자 B의 Repository입니다.
/// 제외 날짜에는 자동 일정만 배치하지 않으며 고정 일정은 계속 등록할 수 있습니다.
/// </summary>
public sealed class ExcludedDateRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public ExcludedDateRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>현재 사용자가 등록한 모든 자동배치 제외 날짜를 가져옵니다.</summary>
    /// <returns>ExcludedDate 객체 목록이며, 결과가 없으면 빈 List입니다.</returns>
    public Task<List<ExcludedDate>> GetAllAsync()
    {
        // 실제 구현: 현재 user_id의 모든 제외 날짜를 SELECT합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>자동배치 계산 기간 안의 제외 날짜만 가져옵니다.</summary>
    /// <param name="fromDate">조회할 첫 날짜입니다.</param>
    /// <param name="throughDate">조회할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>기간 안의 ExcludedDate 목록이며, 없으면 빈 List입니다.</returns>
    public Task<List<ExcludedDate>> GetBetweenAsync(
        DateTime fromDate,
        DateTime throughDate)
    {
        // 실제 구현: 현재 user_id와 날짜 범위를 조건으로 SELECT합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>같은 제외 날짜가 이미 등록되어 있는지 확인합니다.</summary>
    /// <param name="date">중복 여부를 확인할 날짜입니다.</param>
    /// <returns>이미 등록되어 있으면 true, 없으면 false입니다.</returns>
    public Task<bool> ExistsAsync(DateTime date)
    {
        // 실제 구현: 같은 user_id와 excluded_date가 존재하는지 조회합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>제외 날짜 한 건을 DB에 추가합니다.</summary>
    /// <param name="excludedDate">날짜와 선택적인 제외 이유가 담긴 객체입니다.</param>
    /// <returns>DB가 새로 만든 excluded_date_id입니다.</returns>
    public Task<int> AddAsync(ExcludedDate excludedDate)
    {
        // 실제 구현: 현재 user_id, 날짜와 이유를 Parameter로 INSERT합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>현재 사용자의 특정 제외 날짜를 실제로 삭제합니다.</summary>
    /// <param name="date">삭제할 날짜입니다. 제외 날짜에는 상태 컬럼이 없어 날짜로 DELETE합니다.</param>
    /// <returns>삭제된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public Task<bool> RemoveAsync(DateTime date)
    {
        // 실제 구현: 현재 user_id와 excluded_date가 일치하는 행을 DELETE합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>
    /// 기존 제외 날짜를 Form에서 최종 선택한 날짜 목록으로 한 번에 교체합니다.
    /// 기존 행 삭제와 새 행 추가는 하나의 Transaction으로 처리합니다.
    /// </summary>
    /// <param name="dates">사용자가 확인 버튼을 눌렀을 때 최종 선택되어 있는 날짜 목록입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공, 실패하면 기존 상태로 되돌리고 예외가 발생합니다.</returns>
    public Task ReplaceAllAsync(IReadOnlyCollection<DateTime> dates)
    {
        // 실제 구현: 같은 Connection과 Transaction으로 기존 행 DELETE 후 새 행 INSERT를 수행합니다.
        throw CreateNotImplementedException();
    }

    private NotImplementedException CreateNotImplementedException()
    {
        _ = _connectionFactory;
        _ = _currentUserContext.CurrentUserId;
        return new NotImplementedException("구조 확인용이므로 실제 SQL은 아직 없습니다.");
    }
}

using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// planner_settings 테이블의 평일·주말 가용시간과 배정 단위를 담당하는
/// 담당자 B의 Repository입니다. 사용자 한 명당 설정 한 행을 사용합니다.
/// </summary>
public sealed class PlannerSettingsRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public PlannerSettingsRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>
    /// 현재 사용자의 가용시간 설정을 가져옵니다.
    /// 설정 행이 없으면 평일 19~22시, 주말 비활성, 배정 단위 30분인 기본 행을 만든 뒤 반환합니다.
    /// </summary>
    /// <returns>현재 사용자의 PlannerSettings 객체입니다. null을 반환하지 않습니다.</returns>
    public Task<PlannerSettings> GetOrCreateDefaultAsync()
    {
        // 실제 구현: user_id로 SELECT하고 행이 없으면 기본 설정을 INSERT합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>
    /// 가용시간 Form에서 전달한 설정을 저장합니다.
    /// 현재 사용자 행이 있으면 수정하고 없으면 새로 추가합니다.
    /// </summary>
    /// <param name="settings">평일·주말 사용 여부, 시간과 배정 단위가 담긴 객체입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공, 실패하면 예외가 발생합니다.</returns>
    public Task UpsertAsync(PlannerSettings settings)
    {
        // 실제 구현: INSERT ... ON DUPLICATE KEY UPDATE 방식으로 저장합니다.
        throw CreateNotImplementedException();
    }

    private NotImplementedException CreateNotImplementedException()
    {
        _ = _connectionFactory;
        _ = _currentUserContext.CurrentUserId;
        return new NotImplementedException("구조 확인용이므로 실제 SQL은 아직 없습니다.");
    }
}

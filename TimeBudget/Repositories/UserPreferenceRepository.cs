using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// user_preferences 테이블의 테마, 글자 크기와 알림 설정을 담당하는
/// 담당자 B의 후순위 Repository입니다. 사용자 한 명당 설정 한 행을 사용합니다.
/// </summary>
public sealed class UserPreferenceRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public UserPreferenceRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>
    /// 현재 사용자의 환경설정을 가져옵니다.
    /// 설정이 없으면 LIGHT, MEDIUM, 시작 요약 사용 등의 기본 행을 만든 뒤 반환합니다.
    /// </summary>
    /// <returns>현재 사용자의 UserPreference 객체입니다. null을 반환하지 않습니다.</returns>
    public Task<UserPreference> GetOrCreateDefaultAsync()
    {
        // 실제 구현: user_id로 SELECT하고 행이 없으면 기본 환경설정을 INSERT합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>환경설정 Form에서 전달한 테마, 글자 크기와 알림 설정을 저장합니다.</summary>
    /// <param name="preference">화면에서 선택한 환경설정 값이 담긴 객체입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공, 실패하면 예외가 발생합니다.</returns>
    public Task UpsertAsync(UserPreference preference)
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

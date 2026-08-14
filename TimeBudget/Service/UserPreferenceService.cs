using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 테마, 글자 크기, 시작 요약과 일정 알림 환경설정을 담당하는 후순위 Service입니다.
/// UserPreferenceRepository의 SQL이 구현된 뒤 이 Service를 구현합니다.
/// </summary>
public sealed class UserPreferenceService
{
    private readonly UserPreferenceRepository _userPreferenceRepository;

    /// <summary>사용자 환경설정 Repository를 전달받아 보관합니다.</summary>
    public UserPreferenceService(UserPreferenceRepository userPreferenceRepository)
    {
        _userPreferenceRepository = userPreferenceRepository;
    }

    /// <summary>
    /// 현재 사용자의 환경설정을 가져오고 행이 없으면 기본 설정을 생성해 반환합니다.
    /// Repository가 아직 미구현이므로 후순위로 작성해야 합니다.
    /// </summary>
    /// <returns>현재 사용자의 UserPreference 객체입니다.</returns>
    public Task<UserPreference> GetOrCreateDefaultAsync()
    {
        throw CreateNotImplementedException(nameof(GetOrCreateDefaultAsync));
    }

    /// <summary>
    /// 사용자가 선택한 테마, 글자 크기와 알림 설정을 저장합니다.
    /// 값의 범위를 검사한 뒤 UserPreferenceRepository.UpsertAsync()를 호출하도록 구현합니다.
    /// </summary>
    /// <param name="preference">화면에서 선택한 사용자 환경설정입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공입니다.</returns>
    public Task SaveAsync(UserPreference preference)
    {
        throw CreateNotImplementedException(nameof(SaveAsync));
    }

    private NotImplementedException CreateNotImplementedException(string methodName)
    {
        _ = _userPreferenceRepository;
        return new NotImplementedException($"UserPreferenceService.{methodName} 기능은 후순위로 구현해야 합니다.");
    }
}

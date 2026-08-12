using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// categories 테이블의 조회와 수정을 담당하는 담당자 A의 Repository입니다.
/// 개인, 업무, 기타 카테고리와 화면 색상을 DB에서 가져오거나 변경합니다.
/// 현재는 팀원들이 사용할 메서드 모양만 만들었으며 실제 SQL은 아직 없습니다.
/// </summary>
public sealed class CategoryRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public CategoryRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>
    /// 현재 사용자의 사용 중인 카테고리를 화면 표시 순서대로 가져옵니다.
    /// 일정 추가 Form의 카테고리 ComboBox와 카테고리 색상 Form에서 사용합니다.
    /// </summary>
    /// <returns>
    /// Category 객체 목록입니다. 카테고리가 없으면 null이 아니라 빈 List를 반환합니다.
    /// </returns>
    public Task<List<Category>> GetActiveAsync()
    {
        // 실제 구현: user_id, is_active를 조건으로 SELECT하고 sort_order 순으로 정렬합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>카테고리 ID로 현재 사용자의 카테고리 한 건을 가져옵니다.</summary>
    /// <param name="categoryId">찾고 싶은 categories.category_id 값입니다.</param>
    /// <returns>찾은 Category 객체이며, 없으면 null입니다.</returns>
    public Task<Category?> GetByIdAsync(int categoryId)
    {
        // 실제 구현: category_id와 현재 user_id가 모두 일치하는 행을 SELECT합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>
    /// OTHER 카테고리의 화면 표시 이름만 변경합니다.
    /// 새 카테고리 행을 만들지 않고 기존 OTHER 행의 name을 수정합니다.
    /// </summary>
    /// <param name="name">사용자가 새로 입력한 기타 카테고리 표시 이름입니다.</param>
    /// <returns>수정된 행이 있으면 true, 수정할 행이 없으면 false입니다.</returns>
    public Task<bool> UpdateOtherNameAsync(string name)
    {
        // 실제 구현: 현재 user_id와 category_code = OTHER인 행의 name을 UPDATE합니다.
        throw CreateNotImplementedException();
    }

    /// <summary>선택한 카테고리의 화면 색상을 변경합니다.</summary>
    /// <param name="categoryId">색상을 변경할 카테고리 ID입니다.</param>
    /// <param name="colorKey">#7E57C2처럼 #RRGGBB 형식으로 선택한 색상값입니다.</param>
    /// <returns>수정된 행이 있으면 true, 수정할 행이 없으면 false입니다.</returns>
    public Task<bool> UpdateColorAsync(int categoryId, string colorKey)
    {
        // 실제 구현: category_id와 현재 user_id가 일치하는 행의 color_key를 UPDATE합니다.
        throw CreateNotImplementedException();
    }

    private NotImplementedException CreateNotImplementedException()
    {
        _ = _connectionFactory;
        _ = _currentUserContext.CurrentUserId;
        return new NotImplementedException("구조 확인용이므로 실제 SQL은 아직 없습니다.");
    }
}

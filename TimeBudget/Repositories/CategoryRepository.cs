using MySqlConnector;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// categories 테이블의 조회와 수정을 담당하는 담당자 A의 Repository입니다.
/// 개인, 업무, 기타 카테고리와 화면 색상을 DB에서 가져오거나 변경합니다.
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
    public async Task<List<Category>> GetActiveAsync()
    {
        const string sql = @"
SELECT
    category_id,
    user_id,
    category_code,
    name,
    color_key,
    is_editable,
    is_active,
    sort_order,
    created_at,
    updated_at
FROM categories
WHERE user_id = @userId
  AND is_active = TRUE
ORDER BY sort_order, category_id;";

        List<Category> categories = new();

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            categories.Add(ReadCategory(reader));
        }

        return categories;
    }

    /// <summary>카테고리 ID로 현재 사용자의 카테고리 한 건을 가져옵니다.</summary>
    /// <param name="categoryId">찾고 싶은 categories.category_id 값입니다.</param>
    /// <returns>찾은 Category 객체이며, 없으면 null입니다.</returns>
    public async Task<Category?> GetByIdAsync(int categoryId)
    {
        const string sql = @"
SELECT
    category_id,
    user_id,
    category_code,
    name,
    color_key,
    is_editable,
    is_active,
    sort_order,
    created_at,
    updated_at
FROM categories
WHERE category_id = @categoryId
  AND user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@categoryId", MySqlDbType.Int32).Value = categoryId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return ReadCategory(reader);
    }

    /// <summary>
    /// OTHER 카테고리의 화면 표시 이름만 변경합니다.
    /// 새 카테고리 행을 만들지 않고 기존 OTHER 행의 name을 수정합니다.
    /// </summary>
    /// <param name="name">사용자가 새로 입력한 기타 카테고리 표시 이름입니다.</param>
    /// <returns>수정된 행이 있으면 true, 수정할 행이 없으면 false입니다.</returns>
    public async Task<bool> UpdateOtherNameAsync(string name)
    {
        const string sql = @"
UPDATE categories
SET name = @name
WHERE user_id = @userId
  AND category_code = 'OTHER';";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@name", MySqlDbType.VarChar).Value = name;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>선택한 카테고리의 화면 색상을 변경합니다.</summary>
    /// <param name="categoryId">색상을 변경할 카테고리 ID입니다.</param>
    /// <param name="colorKey">#7E57C2처럼 #RRGGBB 형식으로 선택한 색상값입니다.</param>
    /// <returns>수정된 행이 있으면 true, 수정할 행이 없으면 false입니다.</returns>
    public async Task<bool> UpdateColorAsync(int categoryId, string colorKey)
    {
        const string sql = @"
UPDATE categories
SET color_key = @colorKey
WHERE category_id = @categoryId
  AND user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@colorKey", MySqlDbType.VarChar).Value = colorKey;
        command.Parameters.Add("@categoryId", MySqlDbType.Int32).Value = categoryId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static Category ReadCategory(MySqlDataReader reader)
    {
        return new Category
        {
            CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
            CategoryCode = Enum.Parse<CategoryCode>(
                reader.GetString(reader.GetOrdinal("category_code")),
                ignoreCase: true),
            Name = reader.GetString(reader.GetOrdinal("name")),
            ColorKey = reader.GetString(reader.GetOrdinal("color_key")),
            IsEditable = reader.GetBoolean(reader.GetOrdinal("is_editable")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
            SortOrder = reader.GetInt32(reader.GetOrdinal("sort_order")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
            UpdatedAt = reader.GetDateTime(reader.GetOrdinal("updated_at"))
        };
    }
}

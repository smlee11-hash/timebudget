using MySqlConnector;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// schedules 테이블의 자동 일정 원본을 담당하는 담당자 A의 Repository입니다.
/// 사용자가 입력한 작업의 추가, 조회, 수정, 진행시간 반영과 취소를 처리합니다.
/// 실제 시간대 자동배치 계산은 이 클래스가 아니라 ScheduleService가 담당합니다.
/// </summary>
public sealed class ScheduleRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public ScheduleRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>
    /// 현재 사용자의 자동 일정 원본 전체를 가져옵니다.
    /// 검색어가 있으면 제목에 검색어가 포함된 일정만 가져옵니다.
    /// </summary>
    /// <param name="searchText">검색할 제목 일부입니다. 검색하지 않으면 null을 전달하거나 생략합니다.</param>
    /// <returns>Schedule 객체 목록이며, 결과가 없으면 빈 List입니다.</returns>
    public async Task<List<Schedule>> GetAllAsync(string? searchText = null)
    {
        const string sql = @"
SELECT
    schedule_id,
    user_id,
    category_id,
    title,
    memo,
    start_date,
    deadline,
    priority,
    estimated_minutes,
    completed_minutes,
    allow_weekday,
    allow_weekend,
    status,
    created_at,
    updated_at
FROM schedules
WHERE user_id = @userId
  AND (@searchText IS NULL OR title LIKE CONCAT('%', @searchText, '%'))
ORDER BY start_date, deadline, created_at, schedule_id;";

        List<Schedule> schedules = new();
        object searchValue = string.IsNullOrWhiteSpace(searchText)
            ? DBNull.Value
            : searchText.Trim();

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;
        command.Parameters.Add("@searchText", MySqlDbType.VarChar).Value = searchValue;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            schedules.Add(ReadSchedule(reader));
        }

        return schedules;
    }

    /// <summary>자동 일정 ID로 현재 사용자의 일정 원본 한 건을 가져옵니다.</summary>
    /// <param name="scheduleId">찾고 싶은 schedules.schedule_id 값입니다.</param>
    /// <returns>찾은 Schedule 객체이며, 없으면 null입니다.</returns>
    public async Task<Schedule?> GetByIdAsync(int scheduleId)
    {
        const string sql = @"
SELECT
    schedule_id,
    user_id,
    category_id,
    title,
    memo,
    start_date,
    deadline,
    priority,
    estimated_minutes,
    completed_minutes,
    allow_weekday,
    allow_weekend,
    status,
    created_at,
    updated_at
FROM schedules
WHERE schedule_id = @scheduleId
  AND user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return ReadSchedule(reader);
    }

    /// <summary>
    /// 지정한 기간과 날짜 범위가 겹치는 진행 중인 자동 일정 원본을 가져옵니다.
    /// 자동배치 Service가 계산할 작업 목록을 준비할 때 사용합니다.
    /// </summary>
    /// <param name="fromDate">조회할 첫 날짜입니다.</param>
    /// <param name="throughDate">조회할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>기간과 관련된 ACTIVE 상태 Schedule 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<Schedule>> GetActiveBetweenAsync(
        DateTime fromDate,
        DateTime throughDate)
    {
        const string sql = @"
SELECT
    schedule_id,
    user_id,
    category_id,
    title,
    memo,
    start_date,
    deadline,
    priority,
    estimated_minutes,
    completed_minutes,
    allow_weekday,
    allow_weekend,
    status,
    created_at,
    updated_at
FROM schedules
WHERE user_id = @userId
  AND status = 'ACTIVE'
  AND start_date <= @throughDate
  AND deadline >= @fromDate
ORDER BY deadline,
         priority DESC,
         start_date,
         created_at,
         schedule_id;";

        List<Schedule> schedules = new();

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;
        command.Parameters.Add("@fromDate", MySqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@throughDate", MySqlDbType.Date).Value = throughDate.Date;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            schedules.Add(ReadSchedule(reader));
        }

        return schedules;
    }

    /// <summary>검사가 끝난 새 자동 일정 원본을 DB에 추가합니다.</summary>
    /// <param name="schedule">제목, 카테고리, 날짜, 작업시간 등이 담긴 Schedule 객체입니다.</param>
    /// <returns>DB가 새로 만든 schedule_id입니다.</returns>
    public async Task<int> AddAsync(Schedule schedule)
    {
        const string sql = @"
INSERT INTO schedules
(
    user_id,
    category_id,
    title,
    memo,
    start_date,
    deadline,
    priority,
    estimated_minutes,
    allow_weekday,
    allow_weekend
)
VALUES
(
    @userId,
    @categoryId,
    @title,
    @memo,
    @startDate,
    @deadline,
    @priority,
    @estimatedMinutes,
    @allowWeekday,
    @allowWeekend
);";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        AddScheduleInputParameters(command, schedule);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await command.ExecuteNonQueryAsync();
        return checked((int)command.LastInsertedId);
    }

    /// <summary>기존 자동 일정 원본의 입력 정보를 수정합니다.</summary>
    /// <param name="schedule">ScheduleId와 수정할 값이 담긴 Schedule 객체입니다.</param>
    /// <returns>수정된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> UpdateAsync(Schedule schedule)
    {
        const string sql = @"
UPDATE schedules
SET category_id = @categoryId,
    title = @title,
    memo = @memo,
    start_date = @startDate,
    deadline = @deadline,
    priority = @priority,
    estimated_minutes = @estimatedMinutes,
    allow_weekday = @allowWeekday,
    allow_weekend = @allowWeekend
WHERE schedule_id = @scheduleId
  AND user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        AddScheduleInputParameters(command, schedule);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = schedule.ScheduleId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>
    /// 자동 일정의 누적 완료시간과 전체 상태를 변경합니다.
    /// 사용자가 배정 결과를 완료 또는 부분 완료 처리한 뒤 Service가 호출합니다.
    /// </summary>
    /// <param name="scheduleId">진행상태를 변경할 자동 일정 원본 ID입니다.</param>
    /// <param name="completedMinutes">지금까지 누적된 전체 완료시간(분)입니다.</param>
    /// <param name="status">변경할 일정 상태입니다.</param>
    /// <returns>수정된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> UpdateProgressAsync(
        int scheduleId,
        int completedMinutes,
        ScheduleStatus status)
    {
        const string sql = @"
UPDATE schedules
SET completed_minutes = @completedMinutes,
    status = @status
WHERE schedule_id = @scheduleId
  AND user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@completedMinutes", MySqlDbType.Int32).Value = completedMinutes;
        command.Parameters.Add("@status", MySqlDbType.VarChar).Value = ToDatabaseValue(status);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>자동 일정 행을 실제 삭제하지 않고 CANCELLED 상태로 변경합니다.</summary>
    /// <param name="scheduleId">취소할 schedules.schedule_id 값입니다.</param>
    /// <returns>취소된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> CancelAsync(int scheduleId)
    {
        const string sql = @"
UPDATE schedules
SET status = 'CANCELLED'
WHERE schedule_id = @scheduleId
  AND user_id = @userId
  AND status <> 'CANCELLED';";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static void AddScheduleInputParameters(
        MySqlCommand command,
        Schedule schedule)
    {
        command.Parameters.Add("@categoryId", MySqlDbType.Int32).Value = schedule.CategoryId;
        command.Parameters.Add("@title", MySqlDbType.VarChar).Value = schedule.Title;
        command.Parameters.Add("@memo", MySqlDbType.Text).Value =
            schedule.Memo is null ? DBNull.Value : schedule.Memo;
        command.Parameters.Add("@startDate", MySqlDbType.Date).Value = schedule.StartDate.Date;
        command.Parameters.Add("@deadline", MySqlDbType.Date).Value = schedule.Deadline.Date;
        command.Parameters.Add("@priority", MySqlDbType.Int32).Value = (int)schedule.Priority;
        command.Parameters.Add("@estimatedMinutes", MySqlDbType.Int32).Value =
            schedule.EstimatedMinutes;
        command.Parameters.Add("@allowWeekday", MySqlDbType.Bool).Value = schedule.AllowWeekday;
        command.Parameters.Add("@allowWeekend", MySqlDbType.Bool).Value = schedule.AllowWeekend;
    }

    private static Schedule ReadSchedule(MySqlDataReader reader)
    {
        int memoOrdinal = reader.GetOrdinal("memo");

        return new Schedule
        {
            ScheduleId = reader.GetInt32(reader.GetOrdinal("schedule_id")),
            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
            CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
            Title = reader.GetString(reader.GetOrdinal("title")),
            Memo = reader.IsDBNull(memoOrdinal) ? null : reader.GetString(memoOrdinal),
            StartDate = reader.GetDateTime(reader.GetOrdinal("start_date")),
            Deadline = reader.GetDateTime(reader.GetOrdinal("deadline")),
            Priority = (SchedulePriority)reader.GetInt32(reader.GetOrdinal("priority")),
            EstimatedMinutes = reader.GetInt32(reader.GetOrdinal("estimated_minutes")),
            CompletedMinutes = reader.GetInt32(reader.GetOrdinal("completed_minutes")),
            AllowWeekday = reader.GetBoolean(reader.GetOrdinal("allow_weekday")),
            AllowWeekend = reader.GetBoolean(reader.GetOrdinal("allow_weekend")),
            Status = Enum.Parse<ScheduleStatus>(
                reader.GetString(reader.GetOrdinal("status")),
                ignoreCase: true),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
            UpdatedAt = reader.GetDateTime(reader.GetOrdinal("updated_at"))
        };
    }

    private static string ToDatabaseValue(ScheduleStatus status)
    {
        return status.ToString().ToUpperInvariant();
    }
}

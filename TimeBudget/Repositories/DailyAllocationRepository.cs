using MySqlConnector;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// daily_allocations 테이블의 실제 자동배치 결과를 담당하는 담당자 A의 Repository입니다.
/// 자동배치 계산은 Service가 하고, 이 클래스는 계산된 결과를 DB에 저장하거나 조회합니다.
/// </summary>
public sealed class DailyAllocationRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public DailyAllocationRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>배정 결과 ID로 현재 사용자의 자동배치 결과 한 구간을 가져옵니다.</summary>
    /// <param name="allocationId">찾고 싶은 daily_allocations.allocation_id 값입니다.</param>
    /// <returns>찾은 DailyAllocation 객체이며, 없으면 null입니다.</returns>
    public async Task<DailyAllocation?> GetByIdAsync(int allocationId)
    {
        const string sql = @"
SELECT
    da.allocation_id,
    da.schedule_id,
    da.allocation_date,
    da.start_time,
    da.end_time,
    da.allocated_minutes,
    da.completed_minutes,
    da.status,
    da.execution_memo,
    da.created_at,
    da.updated_at
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE da.allocation_id = @allocationId
  AND s.user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@allocationId", MySqlDbType.Int32).Value = allocationId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return ReadDailyAllocation(reader);
    }

    /// <summary>특정 날짜에 배정된 현재 사용자의 자동 일정 시간 구간을 가져옵니다.</summary>
    /// <param name="date">달력이나 오늘 일정 화면에서 조회할 날짜입니다.</param>
    /// <returns>시작 시각 순서의 DailyAllocation 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<DailyAllocation>> GetByDateAsync(DateTime date)
    {
        const string sql = @"
SELECT
    da.allocation_id,
    da.schedule_id,
    da.allocation_date,
    da.start_time,
    da.end_time,
    da.allocated_minutes,
    da.completed_minutes,
    da.status,
    da.execution_memo,
    da.created_at,
    da.updated_at
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE da.allocation_date = @date
  AND s.user_id = @userId
ORDER BY da.start_time, da.allocation_id;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@date", MySqlDbType.Date).Value = date.Date;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await ReadListAsync(command);
    }

    /// <summary>지정한 기간에 배정된 현재 사용자의 모든 자동 일정 시간 구간을 가져옵니다.</summary>
    /// <param name="fromDate">조회할 첫 날짜입니다.</param>
    /// <param name="throughDate">조회할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>기간 안의 DailyAllocation 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<DailyAllocation>> GetBetweenAsync(
        DateTime fromDate,
        DateTime throughDate)
    {
        const string sql = @"
SELECT
    da.allocation_id,
    da.schedule_id,
    da.allocation_date,
    da.start_time,
    da.end_time,
    da.allocated_minutes,
    da.completed_minutes,
    da.status,
    da.execution_memo,
    da.created_at,
    da.updated_at
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE da.allocation_date BETWEEN @fromDate AND @throughDate
  AND s.user_id = @userId
ORDER BY da.allocation_date, da.start_time, da.allocation_id;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@fromDate", MySqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@throughDate", MySqlDbType.Date).Value = throughDate.Date;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await ReadListAsync(command);
    }

    /// <summary>자동 일정 원본 한 건에서 만들어진 모든 배정 결과를 가져옵니다.</summary>
    /// <param name="scheduleId">배정 결과를 확인할 schedules.schedule_id 값입니다.</param>
    /// <returns>해당 Schedule의 DailyAllocation 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<DailyAllocation>> GetByScheduleAsync(int scheduleId)
    {
        const string sql = @"
SELECT
    da.allocation_id,
    da.schedule_id,
    da.allocation_date,
    da.start_time,
    da.end_time,
    da.allocated_minutes,
    da.completed_minutes,
    da.status,
    da.execution_memo,
    da.created_at,
    da.updated_at
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE da.schedule_id = @scheduleId
  AND s.user_id = @userId
ORDER BY da.allocation_date, da.start_time, da.allocation_id;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await ReadListAsync(command);
    }

    /// <summary>
    /// 재계산 기준 시각 이후의 PLANNED 결과를 지우고 새 자동배치 결과로 교체합니다.
    /// 기존 결과 삭제와 새 결과 추가를 반드시 하나의 Transaction으로 처리합니다.
    /// 완료, 부분 완료, 미완료와 과거 결과는 삭제하지 않습니다.
    /// </summary>
    /// <param name="recalculationBoundary">이 시각 이후의 예정 결과만 교체한다는 기준 시각입니다.</param>
    /// <param name="newAllocations">ScheduleService가 새로 계산한 배정 결과 목록입니다.</param>
    /// <returns>별도 값은 없으며, 실패하면 예외가 발생하고 전체 작업이 취소됩니다.</returns>
    public async Task ReplaceFuturePlannedAsync(
        DateTime recalculationBoundary,
        IReadOnlyCollection<DailyAllocation> newAllocations)
    {
        const string deleteSql = @"
DELETE da
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE s.user_id = @userId
  AND da.status = 'PLANNED'
  AND TIMESTAMP(da.allocation_date, da.start_time) >= @recalculationBoundary;";

        const string insertSql = @"
INSERT INTO daily_allocations
(
    schedule_id,
    allocation_date,
    start_time,
    end_time,
    allocated_minutes,
    completed_minutes,
    status,
    execution_memo
)
SELECT
    @scheduleId,
    @allocationDate,
    @startTime,
    @endTime,
    @allocatedMinutes,
    0,
    'PLANNED',
    NULL
FROM schedules AS s
WHERE s.schedule_id = @scheduleId
  AND s.user_id = @userId
  AND s.status = 'ACTIVE';";

        ArgumentNullException.ThrowIfNull(newAllocations);

        foreach (DailyAllocation allocation in newAllocations)
        {
            DateTime allocationStart = allocation.AllocationDate.Date + allocation.StartTime;
            if (allocationStart < recalculationBoundary)
            {
                throw new ArgumentException(
                    "새 자동배치 결과에는 재계산 기준 시각 이전 구간을 포함할 수 없습니다.",
                    nameof(newAllocations));
            }
        }

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            await using (MySqlCommand deleteCommand = new(deleteSql, connection, transaction))
            {
                deleteCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value =
                    _currentUserContext.CurrentUserId;
                deleteCommand.Parameters.Add("@recalculationBoundary", MySqlDbType.DateTime).Value =
                    recalculationBoundary;

                await deleteCommand.ExecuteNonQueryAsync();
            }

            foreach (DailyAllocation allocation in newAllocations)
            {
                await using MySqlCommand insertCommand = new(insertSql, connection, transaction);
                insertCommand.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value =
                    allocation.ScheduleId;
                insertCommand.Parameters.Add("@allocationDate", MySqlDbType.Date).Value =
                    allocation.AllocationDate.Date;
                insertCommand.Parameters.Add("@startTime", MySqlDbType.Time).Value = allocation.StartTime;
                insertCommand.Parameters.Add("@endTime", MySqlDbType.Time).Value = allocation.EndTime;
                insertCommand.Parameters.Add("@allocatedMinutes", MySqlDbType.Int32).Value =
                    allocation.AllocatedMinutes;
                insertCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value =
                    _currentUserContext.CurrentUserId;

                int insertedRows = await insertCommand.ExecuteNonQueryAsync();
                if (insertedRows != 1)
                {
                    throw new InvalidOperationException(
                        $"현재 사용자의 자동 일정 ID {allocation.ScheduleId}을(를) 찾지 못했습니다.");
                }
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>배정 결과 한 구간의 실제 완료시간, 상태와 실행 메모를 저장합니다.</summary>
    /// <param name="allocationId">실행 결과를 기록할 배정 결과 ID입니다.</param>
    /// <param name="completedMinutes">이 배정 구간에서 실제 완료한 시간(분)입니다.</param>
    /// <param name="status">부분 완료, 완료, 미완료 등의 실행 상태입니다.</param>
    /// <param name="executionMemo">사용자가 남긴 실행 결과 메모이며 없으면 null입니다.</param>
    /// <returns>수정된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> UpdateExecutionResultAsync(
        int allocationId,
        int completedMinutes,
        AllocationStatus status,
        string? executionMemo)
    {
        const string sql = @"
UPDATE daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
SET da.completed_minutes = @completedMinutes,
    da.status = @status,
    da.execution_memo = @executionMemo
WHERE da.allocation_id = @allocationId
  AND s.user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@completedMinutes", MySqlDbType.Int32).Value = completedMinutes;
        command.Parameters.Add("@status", MySqlDbType.VarChar).Value = ToDatabaseValue(status);
        command.Parameters.Add("@executionMemo", MySqlDbType.VarChar).Value =
            executionMemo is null ? DBNull.Value : executionMemo;
        command.Parameters.Add("@allocationId", MySqlDbType.Int32).Value = allocationId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await command.ExecuteNonQueryAsync() > 0;
    }

    private static async Task<List<DailyAllocation>> ReadListAsync(MySqlCommand command)
    {
        List<DailyAllocation> allocations = new();

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            allocations.Add(ReadDailyAllocation(reader));
        }

        return allocations;
    }

    private static DailyAllocation ReadDailyAllocation(MySqlDataReader reader)
    {
        int memoOrdinal = reader.GetOrdinal("execution_memo");

        return new DailyAllocation
        {
            AllocationId = reader.GetInt32(reader.GetOrdinal("allocation_id")),
            ScheduleId = reader.GetInt32(reader.GetOrdinal("schedule_id")),
            AllocationDate = reader.GetDateTime(reader.GetOrdinal("allocation_date")),
            StartTime = reader.GetTimeSpan(reader.GetOrdinal("start_time")),
            EndTime = reader.GetTimeSpan(reader.GetOrdinal("end_time")),
            AllocatedMinutes = reader.GetInt32(reader.GetOrdinal("allocated_minutes")),
            CompletedMinutes = reader.GetInt32(reader.GetOrdinal("completed_minutes")),
            Status = Enum.Parse<AllocationStatus>(
                reader.GetString(reader.GetOrdinal("status")),
                ignoreCase: true),
            ExecutionMemo = reader.IsDBNull(memoOrdinal) ? null : reader.GetString(memoOrdinal),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
            UpdatedAt = reader.GetDateTime(reader.GetOrdinal("updated_at"))
        };
    }

    private static string ToDatabaseValue(AllocationStatus status)
    {
        return status.ToString().ToUpperInvariant();
    }
}

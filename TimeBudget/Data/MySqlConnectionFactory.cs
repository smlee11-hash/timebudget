using MySqlConnector;
using System.Text.Json;

namespace TimeBudget.Data;

/// <summary>
/// DB 설정 파일에서 연결 문자열을 읽고 MySQL 연결 객체를 만드는 클래스입니다.
/// CardGame의 LoadConnectionString()을 Repository마다 두지 않고 이곳 한 군데에 모은 구조입니다.
/// </summary>
public sealed class MySqlConnectionFactory
{
    /// <summary>
    /// dbsettings.json에서 읽은 연결 문자열을 보관합니다.
    /// 프로그램 시작 시 한 번 읽고, 각 Repository가 연결을 만들 때 다시 사용합니다.
    /// </summary>
    private readonly string _connectionString;

    /// <summary>
    /// MySqlConnectionFactory 객체를 만들 때 연결 문자열을 한 번 읽습니다.
    /// </summary>
    public MySqlConnectionFactory()
    {
        _connectionString = LoadConnectionString();
    }

    /// <summary>
    /// CardGame에서 사용했던 방식처럼 JSON 파일에서 연결 문자열을 읽습니다.
    /// 이 메서드는 DB에 접속하지 않고 접속에 필요한 문자열만 가져옵니다.
    /// </summary>
    /// <returns>서버 주소, DB 이름, 계정 등이 들어 있는 연결 문자열입니다.</returns>
    private static string LoadConnectionString()
    {
        // 실행 중인 프로그램 폴더에서 dbsettings.json의 전체 경로를 만듭니다.
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "dbsettings.json");

        // 설정 파일의 모든 글자를 읽습니다.
        string jsonText = File.ReadAllText(path);

        // JSON 안에서 ConnectionStrings -> TimeBudgetDb 값을 찾습니다.
        using JsonDocument document = JsonDocument.Parse(jsonText);
        string? connectionString = document
            .RootElement
            .GetProperty("ConnectionStrings")
            .GetProperty("TimeBudgetDb")
            .GetString();

        // 연결 문자열이 없으면 DB 작업을 시작할 수 없으므로 이유가 분명한 예외를 냅니다.
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "dbsettings.json에서 TimeBudgetDb 연결 문자열을 찾지 못했습니다.");
        }

        return connectionString;
    }

    /// <summary>
    /// Repository가 사용할 새 MySQL 연결 객체를 만듭니다.
    /// 이 메서드만 호출하면 연결 객체만 만들어지고, 실제 접속은 아직 하지 않습니다.
    /// Repository에서 connection.OpenAsync()를 호출할 때 실제 DB에 접속합니다.
    /// </summary>
    /// <returns>아직 열리지 않은 새 MySqlConnection 객체입니다.</returns>
    public MySqlConnection CreateConnection()
    {
        return new MySqlConnection(_connectionString);
    }
}

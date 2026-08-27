# Windows 개발 환경 설정

이 문서는 새 Windows PC에 TimeBudget 코드와 **빈 로컬 MySQL 데이터베이스**를 준비하는 절차입니다. Git은 코드와 DB 구조만 동기화하며, 기존 PC의 일정 데이터와 MySQL 계정·비밀번호는 가져오지 않습니다.

## 1. 필요한 프로그램

- Windows 10 또는 11
- Git for Windows
- .NET 8 SDK
- Visual Studio 2022 17.8 이상과 **.NET 데스크톱 개발** 워크로드(선택)
- MySQL Server 8.0.16 이상
- MySQL Workbench 또는 `mysql` 명령줄 도구
- 이 비공개 저장소에 접근 가능한 GitHub 계정

Codex 앱은 선택 사항입니다. 사용할 때는 복제한 저장소의 루트를 프로젝트로 엽니다.

설치 확인:

```powershell
git --version
dotnet --list-sdks
mysql --version
```

`mysql` 명령을 찾지 못해도 MySQL Workbench에서 아래 SQL 파일을 실행할 수 있습니다.

## 2. 저장소 받기

```powershell
git clone --branch portfolio-main --single-branch https://github.com/smlee11-hash/2026-Moble-1st-Team-Project.git
Set-Location .\2026-Moble-1st-Team-Project
git branch --show-current
```

마지막 결과가 `portfolio-main`이어야 합니다. 비공개 저장소이므로 처음 받을 때 브라우저에서 GitHub 로그인이 필요할 수 있습니다.

정상 기준:

- 저장소 루트에 `TimeBudget.sln`, `README.md`, `AGENTS.md`가 있음
- 현재 브랜치가 `portfolio-main`

## 3. 신규 데이터베이스와 테이블 만들기

MySQL Workbench에서 로컬 서버에 관리자 계정으로 접속한 뒤 다음 파일 전체를 순서대로 실행합니다.

1. `SQL/01_create_database.sql`
2. `SQL/02_create_tables.sql`

명령줄을 쓴다면 저장소 루트에서 관리자 계정으로 접속합니다.

```powershell
mysql --default-character-set=utf8mb4 -u root -p
```

MySQL 프롬프트에서 실행합니다.

```sql
source SQL/01_create_database.sql;
source SQL/02_create_tables.sql;
```

> 새 DB에는 `01`, `02`만 실행합니다. `03`, `04`는 구형 DB 업그레이드용이고, `05`는 일부 기존 배정 데이터를 실제 삭제하는 정리 스크립트이므로 신규 설치 과정에서 실행하지 않습니다.

`02_create_tables.sql` 끝의 `SHOW TABLES` 결과에 다음 8개 테이블이 보여야 합니다.

- `users`
- `categories`
- `schedules`
- `fixed_schedules`
- `daily_allocations`
- `planner_settings`
- `user_preferences`
- `excluded_dates`

## 4. 로컬 애플리케이션용 MySQL 사용자 만들기

예제 연결 문자열은 `timebudget_app` 사용자를 사용하지만, 스키마 SQL은 해당 계정을 자동 생성하지 않습니다. 관리자 계정으로 접속한 MySQL Workbench의 새 쿼리에서 아래 SQL을 실행합니다.

`YOUR_LOCAL_PASSWORD`는 그대로 쓰지 말고 이 PC에서만 사용할 별도의 강한 비밀번호로 바꿉니다.

```sql
CREATE USER IF NOT EXISTS 'timebudget_app'@'localhost'
    IDENTIFIED BY 'YOUR_LOCAL_PASSWORD';

ALTER USER 'timebudget_app'@'localhost'
    IDENTIFIED BY 'YOUR_LOCAL_PASSWORD';

GRANT SELECT, INSERT, UPDATE, DELETE
    ON timebudget_db.*
    TO 'timebudget_app'@'localhost';

SHOW GRANTS FOR 'timebudget_app'@'localhost';
```

실제 비밀번호는 저장소의 SQL 파일, README, Issue 또는 화면 캡처에 기록하지 않습니다.

계정과 기본 데이터가 준비됐는지 읽기 전용으로 확인할 수 있습니다.

```powershell
mysql --default-character-set=utf8mb4 -u timebudget_app -p --database=timebudget_db --execute="SHOW TABLES; SELECT user_id, display_name FROM users WHERE user_id = 1;"
```

정상이라면 테이블 8개와 `user_id = 1`, `로컬 사용자` 행이 표시됩니다.

## 5. 연결 문자열 설정

### 권장: 사용자 전용 설정 파일

저장소 밖의 다음 위치를 사용합니다.

```text
%LocalAppData%\TimeBudget\dbsettings.json
```

저장소 루트에서 PowerShell로 예제 파일을 복사합니다.

```powershell
$timeBudgetSettingsDir = Join-Path $env:LOCALAPPDATA 'TimeBudget'
$timeBudgetSettingsPath = Join-Path $timeBudgetSettingsDir 'dbsettings.json'
New-Item -ItemType Directory -Path $timeBudgetSettingsDir -Force | Out-Null

if (-not (Test-Path -LiteralPath $timeBudgetSettingsPath)) {
    Copy-Item -LiteralPath '.\TimeBudget\dbsettings.example.json' -Destination $timeBudgetSettingsPath
}

notepad.exe $timeBudgetSettingsPath
```

복사한 파일에서 `CHANGE_ME`만 4단계에서 정한 실제 로컬 비밀번호로 바꿉니다. DB명·사용자명·포트를 다르게 구성했다면 함께 수정합니다. `Character Set=utf8mb4;UseAffectedRows=false;`는 유지합니다.

이 파일은 저장소 안에 두거나 Commit하지 않습니다.

### 대안: 현재 PowerShell 세션의 환경 변수

```powershell
$env:TIMEBUDGET_DB_CONNECTION_STRING = "Server=localhost;Port=3306;Database=timebudget_db;User ID=timebudget_app;Password=YOUR_LOCAL_PASSWORD;Character Set=utf8mb4;UseAffectedRows=false;"
```

이 값은 현재 PowerShell 창에만 적용됩니다. 실제 값을 문서, 캡처, Git 기록에 남기지 않습니다.

앱이 연결 문자열을 찾는 우선순위는 다음과 같습니다.

1. `TIMEBUDGET_DB_CONNECTION_STRING`
2. `TIMEBUDGET_DBSETTINGS_PATH`가 가리키는 JSON 파일
3. `%LocalAppData%\TimeBudget\dbsettings.json`
4. 실행 출력 폴더의 기존 `dbsettings.json`

예전에 설정한 환경 변수가 남아 있으면 `%LocalAppData%` 파일보다 우선하므로, 설정이 맞는데도 연결이 실패할 때 먼저 확인합니다.

## 6. 복원, 빌드, 실행

저장소 루트에서 실행합니다.

```powershell
dotnet restore .\TimeBudget.sln
dotnet build .\TimeBudget.sln --configuration Debug --no-restore
dotnet run --project .\TimeBudget\TimeBudget.csproj
```

첫 복원에는 `MySqlConnector` 패키지를 받기 위한 인터넷 연결이 필요합니다. 또는 Visual Studio에서 `TimeBudget.sln`을 열고 `TimeBudget` 프로젝트를 시작합니다.

## 7. 정상 실행 확인

프로그램은 DB 설정이 없어도 화면 확인용 제한 상태로 창을 열 수 있습니다. 따라서 **창이 열리는 것만으로 설치 성공이라고 판단하지 않습니다.**

다음을 모두 확인합니다.

- 빌드 성공
- 4단계 확인 명령에서 테이블 8개와 로컬 사용자 조회 성공
- 실행 시 `데이터베이스 설정 확인` 경고가 표시되지 않음
- 홈 요약이 `Service 연결 전` 또는 `DB 조회 실패` 상태가 아님
- 일정 추가 창에서 기본 카테고리 `개인`, `업무`, `기타`가 조회됨
- 달력, 가용시간과 제외 날짜 화면을 열 수 있음
- 테스트 일정을 추가하고 자동배치 미리보기를 생성할 수 있음

테스트 데이터를 추가했다면 삭제하거나 취소해 로컬 DB를 정리합니다.

## 8. 자주 발생하는 문제

| 증상 | 확인할 내용 |
| --- | --- |
| `dotnet` 명령을 찾지 못함 | .NET 8 SDK 설치 후 터미널을 다시 엽니다. |
| WinForms 대상 관련 빌드 오류 | Visual Studio 2022 17.8 이상과 `.NET 데스크톱 개발` 워크로드를 확인합니다. |
| `NU1301` | NuGet 네트워크 또는 프록시 연결을 확인합니다. |
| `mysql` 명령을 찾지 못함 | MySQL Client의 `bin` 경로를 확인하거나 Workbench를 사용합니다. |
| `Unknown collation 'utf8mb4_0900_ai_ci'` | MySQL 5.7 또는 MariaDB가 아닌 MySQL 8을 사용 중인지 확인합니다. |
| `Access denied for user 'timebudget_app'` | JSON의 계정·비밀번호와 4단계의 계정·권한을 대조합니다. |
| `Unknown database` 또는 `Table doesn't exist` | 관리자 계정으로 `01`, `02`를 순서대로 적용했는지 확인합니다. |
| 설정 경고가 계속 표시됨 | `CHANGE_ME`, JSON 형식과 더 높은 우선순위의 환경 변수를 확인합니다. |
| 연결되지만 기존 PC 데이터가 없음 | Git은 MySQL 데이터를 동기화하지 않습니다. 데이터 이전은 별도 백업·복원이 필요합니다. |

## 9. 현재 재현성 한계

- 기존 PC 데이터를 옮기려면 별도의 안전한 DB 백업·복원 절차가 필요합니다.
- 스키마 버전 테이블이 없어 기존 DB에 어느 변경 SQL까지 적용됐는지 자동 판별하지 못합니다.
- 현재 테스트 프로젝트가 없어 복원·빌드와 수동 DB 확인이 기본 검증입니다.
- `global.json`, 패키지 잠금 파일과 Docker 환경이 없어 SDK 패치 버전과 DB 환경이 완전히 고정되지는 않습니다.

이 한계는 문제가 숨겨졌다는 뜻이 아니라, 이후 포트폴리오 개선 항목으로 다룰 근거입니다.

## 10. 작업 시작 전 확인

```powershell
git status
git branch --show-current
dotnet build .\TimeBudget.sln
```

- `portfolio-main`에 직접 큰 변경을 시작하지 않습니다.
- Issue에 맞는 작업 브랜치를 먼저 만듭니다.
- `dbsettings.json`, DB 백업, `.vs`, `bin`, `obj`가 Git 변경에 포함되지 않았는지 확인합니다.
- 전체 작업 순서는 `docs/GITHUB_GUIDE.md`를 따릅니다.

## 11. 새 Codex 작업 시작 예시

Codex 앱에서 이 저장소의 루트를 프로젝트로 연 뒤 다음처럼 요청합니다.

```text
AGENTS.md와 연결된 문서를 먼저 읽고 현재 브랜치와 빌드 상태를 확인해줘.
그다음 Issue 번호와 완료 조건을 요약하고, 범위를 넓히지 않는 작업 계획을 세워줘.
```

Codex가 다른 PC에서 했던 이전 대화를 알고 있다고 가정하지 말고 Issue 번호와 원하는 작업을 함께 전달합니다.



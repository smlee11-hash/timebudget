# TimeBudget 프로그램 구조

이 문서는 TimeBudget의 현재 실행 구조와 코드를 수정할 때 지켜야 할 경계를 설명합니다. 처음 보는 사람과 새 Codex 작업이 저장소를 빠르게 이해하기 위한 문서입니다.

## 1. 한눈에 보는 구조

TimeBudget은 .NET 8 Windows Forms 애플리케이션입니다. ORM 없이 `MySqlConnector`와 매개변수화 SQL을 사용합니다.

```text
Program.cs
   │ 구체 객체 생성 및 연결
   ▼
Forms / UserControls       사용자 입력과 화면 표시
   │
   ▼
Service                    입력 검증, 업무 규칙, 흐름 조정
   │
   ▼
Repository                 SQL, Transaction, DB 행 잠금
   │
   ▼
MySqlConnectionFactory ──► MySQL 8

ScheduleAllocationService ──► ScheduleAllocationCalculator
                                DB를 사용하지 않는 자동배치 계산
```

현재 인터페이스나 DI 컨테이너는 없습니다. `TimeBudget/Program.cs`가 Repository와 Service를 직접 만들고 `MainForm`에 전달합니다.

## 2. 프로그램 시작 과정

`Program.Main()`의 실행 순서는 다음과 같습니다.

1. WinForms 초기화
2. `MySqlConnectionFactory`와 `LocalUserContext` 생성
3. Repository 생성
4. Service 생성
5. Service를 `MainForm`에 전달
6. 메인 창 실행

`LocalUserContext`는 로그인 기능이 없는 현재 버전에서 사용자 ID `1`을 사용합니다. 여러 사용자가 함께 쓰는 로그인·공유 구조는 아직 구현되지 않았습니다.

DB 연결 문자열은 다음 순서로 찾습니다.

1. `TIMEBUDGET_DB_CONNECTION_STRING`
2. `TIMEBUDGET_DBSETTINGS_PATH`가 가리키는 JSON
3. `%LocalAppData%\TimeBudget\dbsettings.json`
4. 실행 폴더의 기존 개발용 `dbsettings.json`

설정이 없거나 잘못되면 `Program.cs`는 Service를 연결하지 않은 상태로 UI를 엽니다. 이 상태는 화면 확인용이며 정상적인 DB 실행 상태가 아닙니다. 새 PC 설정은 `SETUP_WINDOWS.md`를 따릅니다.

## 3. 폴더별 책임

| 위치 | 책임 | 대표 예시 |
| --- | --- | --- |
| `TimeBudget/Forms` | 화면 구성, 사용자 입력, 결과 표시 | `MainForm`, `ScheduleManagementControl`, `AutoAllocationControl` |
| `TimeBudget/Service` | 입력 검증, 업무 규칙, 여러 Repository 작업 조정 | `ScheduleService`, `CalendarService`, `ScheduleAllocationService` |
| `TimeBudget/Repositories` | SQL 실행, Transaction과 잠금 | `ScheduleRepository`, `DailyAllocationRepository` |
| `TimeBudget/Data` | MySQL 연결 생성과 설정 읽기 | `MySqlConnectionFactory` |
| `TimeBudget/Context` | 현재 로컬 사용자 범위 | `LocalUserContext` |
| `TimeBudget/Models` | DB 중심 도메인 데이터 | `Schedule`, `DailyAllocation`, `FixedSchedule` |
| `TimeBudget/Dtos` | 화면·입력·계산 사이 전달 데이터 | `CalendarEntry`, `AutoSchedulePreview` |
| `TimeBudget/Ui` | 공통 UI 테마 | `UiTheme` |
| `SQL` | 신규 DB 스키마와 기존 DB 변경 SQL | `01_create_database.sql`, `02_create_tables.sql` |

새 코드를 어디에 둘지 판단할 때 다음 기준을 사용합니다.

| 변경 내용 | 기본 위치 |
| --- | --- |
| 버튼, 입력창, 화면 표시 | `Forms` |
| 입력값 검증과 업무 규칙 | `Service` |
| 자동배치 계산 규칙 | `ScheduleAllocationCalculator` |
| SQL과 DB Transaction | `Repositories` |
| DB 연결 설정 | `Data/MySqlConnectionFactory` |
| 테이블·제약 변경 | `SQL`과 관련 Repository, 설정 문서 |

## 4. 실제 화면 구성

`MainForm.BuildPages()`가 현재 사용되는 주요 페이지를 만듭니다.

| 기능 | 화면 구성 요소 | 연결되는 Service |
| --- | --- | --- |
| 홈·달력 | `MainForm`, `SelectedDayScheduleControl` | `CalendarService`, `DailyAllocationService` |
| 일정 관리 | `ScheduleManagementControl`, `ScheduleAddForm` | `ScheduleService`, `FixedScheduleService`, `CategoryService` |
| 자동배치 | `AutoAllocationControl` | `ScheduleAllocationService` |
| 가용시간·제외 날짜 | `AvailabilityForm`, `ExcludedDatesForm` | `AvailabilityService` |
| 카테고리 관리 | `CategoryColorForm` | `CategoryService` |
| 시작 시 오늘 요약 | `TodayScheduleForm` | `CalendarService` |

중요한 화면 흐름:

- `MainForm_Shown()`은 홈 자료를 읽고 오늘 일정 창을 한 번 표시합니다.
- `SelectedDayScheduleControl`은 선택 날짜의 자동배치와 고정 일정을 함께 표시합니다.
- `ScheduleManagementControl`은 자동 일정과 고정 일정의 조회·등록·수정·취소를 담당합니다.
- `AutoAllocationControl`은 미리보기와 저장 요청만 담당하고 실제 계산은 Service에 맡깁니다.

## 5. 주요 Service 역할

| Service | 역할 |
| --- | --- |
| `CalendarService` | 달력, 선택 날짜와 오늘 요약용 데이터 조합 |
| `ScheduleService` | 자동 일정 입력 검증과 조회·등록·수정·취소 |
| `FixedScheduleService` | 고정 일정 입력 검증, 겹침 안내와 변경 |
| `DailyAllocationService` | 완료·부분완료·미완료 실행 결과 처리 |
| `AvailabilityService` | 평일·주말 가용시간과 제외 날짜 조회·저장 |
| `CategoryService` | 카테고리 검증, 추가·비활성화·색상 변경 |
| `ScheduleAllocationService` | 자동배치 자료 조회, 미리보기, 변경 감지와 저장 조정 |
| `ScheduleAllocationCalculator` | DB를 사용하지 않는 자동배치 계산 |

Repository는 `TimeBudget/Repositories` 아래에 있으며 각 테이블과 관련된 SQL과 Transaction을 소유합니다.

## 6. 핵심 데이터 관계

```text
users
├─ categories
├─ schedules
│  └─ daily_allocations
├─ fixed_schedules
├─ planner_settings
├─ excluded_dates
└─ user_preferences
```

- `Schedule`: 작업량, 우선순위와 마감일을 가진 자동 일정 원본
- `DailyAllocation`: 계산된 날짜별 시간 구간과 실행 결과
- `FixedSchedule`: 이동할 수 없는 날짜·시간 지정 일정
- `PlannerSettings`: 평일·주말 가용시간과 배정 단위
- `ExcludedDate`: 자동배치에서 제외할 날짜
- `Category`: 사용자별 일정 분류와 표시 색상

`user_preferences` 테이블과 관련 코드가 있지만 현재 UI·시작 구성에는 연결되지 않은 후순위 기능입니다.

## 7. 자동배치의 핵심 흐름

### 7.1 미리보기

```text
AutoAllocationControl
  → ScheduleAllocationService.PreviewAsync()
  → 일정·설정·고정 일정·제외 날짜·기존 배정 조회
  → AllocationCalculationInput 생성
  → ScheduleAllocationCalculator.Calculate()
  → 화면용 AutoSchedulePreview 반환
```

새 계산에서도 다음 기존 배정은 보존합니다.

- 완료·부분완료·미완료 실행 기록
- 재계산 기준 시각보다 먼저 시작한 기존 `PLANNED` 구간

Calculator는 시작일·마감일, 우선순위, 평일·주말 가용시간, 제외 날짜, 고정 일정과 기존 배정을 반영해 빈 시간에 일정을 배치합니다. DB 조회와 저장은 하지 않습니다.

### 7.2 미리보기 저장

미리보기를 만든 뒤 DB 데이터가 바뀌었을 수 있으므로 본 결과를 그대로 저장하지 않습니다.

1. `ScheduleAllocationService`가 같은 프로그램 안의 저장 요청을 순서대로 처리합니다.
2. 미리보기 값과 시간 구간을 검사합니다.
3. 현재 DB 데이터로 결과를 다시 계산합니다.
4. 원본 데이터를 일정한 순서로 직렬화한 SHA-256 지문과 결과를 비교합니다.
5. `DailyAllocationRepository.ReplaceFuturePlannedAsync()`가 `SERIALIZABLE` Transaction을 시작합니다.
6. 관련 행을 `FOR UPDATE`로 잠그고 원본 지문과 DB 서버 시각을 다시 검사합니다.
7. 재계산 기준 이후의 기존 `PLANNED`를 지우고 새 결과를 삽입합니다.
8. 삭제와 삽입은 함께 Commit되거나 함께 Rollback됩니다.

`ScheduleAllocationService`의 저장 잠금은 같은 프로그램 인스턴스만 보호합니다. 다른 PC나 별도 프로그램과의 동시 변경은 Repository의 Transaction, 행 잠금과 원본 지문 검사가 보호합니다.

### 7.3 실행 결과와 재계산

선택 날짜 화면에서 완료·부분완료·미완료를 저장하면 실행 결과와 원본 일정의 누적 완료시간을 한 Transaction에서 갱신합니다. 그 뒤 자동배치를 다시 계산해 미래 `PLANNED`를 조정합니다.

실행 결과 저장과 후속 자동배치는 서로 다른 Transaction입니다. 따라서 실행 결과 저장은 성공했지만 재배치가 실패할 수 있으며 UI도 두 결과를 구분해 안내합니다.

## 8. Transaction을 특히 보존해야 하는 부분

- 미래 `PLANNED` 전체 교체
- 실행 결과와 원본 일정의 누적 완료시간 동기화
- 가용시간과 제외 날짜 동시 저장
- 고정 일정 추가·수정 시 겹침 재확인과 영향받은 배정 정리
- 일정 수정·취소와 더 이상 유효하지 않은 미래 배정 정리

이 부분을 고칠 때는 사용자 조건, `SERIALIZABLE`, `FOR UPDATE`, Commit/Rollback 범위를 먼저 확인합니다. 실제 실행 기록인 `PARTIAL`, `COMPLETED`, `INCOMPLETE`는 미래 재계산 과정에서 삭제하면 안 됩니다.

## 9. 현재 정리 후보와 주의점

다음 코드는 현재 브랜치에서 실행 경로 밖이거나 호출 지점이 없는 것으로 확인됐습니다.

- `MainForm.BuildLegacySchedulesPage()`
- `MainForm.BuildLegacyAllocationPage()`
- `ScheduleAllocationCalculator`의 일부 이전 슬롯 탐색 메서드
- 현재 연결되지 않은 `UserPreferenceRepository`, `UserPreferenceService`
- 일부 Repository의 대체 공개 메서드와 오버로드
- `DailyAllocationService`에 저장됐지만 사용하지 않는 Repository 필드

하지만 **호출 검색만으로 즉시 삭제하지 않습니다.** 다음 순서를 따릅니다.

1. 자동배치와 관련 동작을 테스트로 고정
2. 내부·외부 참조와 대체 실행 경로 확인
3. 작은 단위로 삭제 또는 분리
4. 빌드, 자동화 테스트와 관련 UI 수동 확인
5. PR에 삭제 근거와 검증 결과 기록

특히 `MainForm`과 `ScheduleAllocationCalculator`는 큰 파일이므로 기능 변경과 대규모 정리를 한 PR에 섞지 않습니다.

## 10. 테스트 현황과 우선순위

현재 `TimeBudget.sln`에는 실행 프로젝트 하나만 있고 테스트 프로젝트가 없습니다. 우선 자동화할 대상은 다음과 같습니다.

1. 자동배치의 우선순위·마감일·제외 날짜·고정 일정·분할 배치 규칙
2. 미리보기 만료와 원본 지문 변경 감지
3. 미래 `PLANNED` 교체 Transaction
4. 실행 결과와 일정 누적 완료시간 동기화
5. 일정·고정 일정·가용시간 변경 시 기존 배정 무효화

세부 개선 순서와 완료 조건은 `ROADMAP.md`를 따릅니다.

## 11. 변경 전 확인표

- 어떤 Issue와 완료 조건을 해결하는가?
- 화면, 업무 규칙, SQL 중 어느 계층의 변경인가?
- 자동배치 계산을 Form 또는 Repository에 새로 넣고 있지 않은가?
- 사용자 ID 조건과 매개변수화 SQL을 유지했는가?
- Transaction이나 실행 결과 보존 규칙에 영향이 있는가?
- 기존 동작을 먼저 테스트로 고정해야 하는가?
- 설치 방법 또는 이 문서를 함께 갱신해야 하는가?



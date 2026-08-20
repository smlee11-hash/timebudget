# TimeBudget Alpha-4.1V

GitHub `Documents` 브랜치의 `Docs/자동배치_규칙_상세설계.md`, `Logs/2026-08-11.md`와 제공된 HTML 시안을 바탕으로 만든 시간 관리 프로그램입니다.

`Alpha-4.1V`는 WinForms 화면에서 Service와 Repository를 거쳐 MySQL 데이터를 조회하고 저장하도록 연결한 버전입니다. Forms/Ui는 SQL이나 Repository를 직접 호출하지 않고 Service를 통해 기능을 사용합니다.

대상 프레임워크는 `.NET 8.0 Windows`입니다.

현재 연결된 주요 동작은 다음과 같습니다.

- 자동 일정과 고정 일정의 조회·추가·수정·취소
- 메인 달력, 선택 날짜 상세 일정, 오늘 일정 요약의 DB 조회
- 자동 일정의 완료 시간 입력 및 완료 상태 반영
- 사용자 정의 카테고리 추가·비활성화와 카테고리 색상 저장
- 평일·주말 가용시간과 제외 날짜 조회·저장
- 자동 배치 미리보기 계산과 계산 결과 저장
- 메인 달력 및 제외 날짜 달력의 연·월 이동과 선택 강조
- 모든 `DateTimePicker`의 날짜 또는 30분 단위 마우스 휠 조작
- 사용자 환경설정(테마·글자 크기·시작 요약·알림)의 Repository·Service 저장 기능

신규 자동 일정은 마감일이 오늘보다 과거이면 등록할 수 없습니다. 가용시간은 `:00` 또는 `:30`인 30분 단위로 저장하며, 가용시간이나 제외 날짜가 바뀌면 이전 조건으로 계산된 미래 `PLANNED` 배정을 자동으로 지웁니다. 자동 일정을 취소할 때는 실행 결과가 없는 `PLANNED` 배정을 모두 지우고 완료·부분완료·미완료 기록은 보존합니다.

일정 수정·취소 버튼은 표에서 일정을 선택하면 활성화됩니다. 자동 배치의 `이 배치로 저장` 버튼은 미리보기 계산이 성공한 뒤 활성화됩니다. DB 설정을 읽지 못한 실행 환경에서는 화면 골격만 표시되고 Service가 필요한 기능은 사용할 수 없습니다.

## 사용자 정의 카테고리

- 기본 카테고리 `PERSONAL`, `WORK`는 비활성화할 수 없습니다.
- 사용자 정의 카테고리는 여러 개의 `CUSTOM` 행으로 저장합니다.
- 삭제 요청은 행을 제거하지 않고 `is_active = FALSE`로 비활성화합니다.
- 같은 이름을 다시 추가하면 기존 `category_id`를 재활성화하고 새 색상을 적용합니다.
- 기존 일정과 자동배치 데이터는 카테고리 비활성화의 영향을 받지 않습니다.

신규 DB는 `SQL/02_create_tables.sql`을 사용합니다. 기존 `OTHER` 구조를 사용하는 DB는 백업 후 `SQL/03_migrate_custom_categories.sql`을 적용합니다. 기존 DB의 가용시간에도 30분 단위 제약을 추가하려면 현재 값이 `:00` 또는 `:30`인지 확인한 뒤 `SQL/04_enforce_availability_half_hour.sql`을 적용합니다. 과거 버전에서 취소 일정에 남은 실행 결과 없는 예정 행은 `SQL/05_cleanup_cancelled_planned_allocations.sql`로 정리할 수 있습니다. DB 원본 백업은 개인정보와 비밀번호 해시를 포함할 수 있으므로 Git에 올리지 않습니다.

## 실행

Visual Studio에서 `TimeBudget.sln`을 열거나 다음 명령을 실행합니다.

```powershell
dotnet run --project .\TimeBudget\TimeBudget.csproj
```

실제 연결 문자열은 프로젝트에 넣지 않습니다. 출력 폴더의 `dbsettings.example.json`을 참고해 다음 우선순위 중 하나로 로컬 설정을 준비합니다.

1. `TIMEBUDGET_DB_CONNECTION_STRING` 환경 변수
2. `TIMEBUDGET_DBSETTINGS_PATH` 환경 변수가 가리키는 JSON 파일
3. `%LocalAppData%\TimeBudget\dbsettings.json`

기존 개발 출력 폴더의 `dbsettings.json`도 마지막 호환 경로로 읽지만, 폴더를 공유하거나 배포하기 전에는 제외해야 합니다. 예제의 `CHANGE_ME`는 실제 비밀번호로 바꾸되 Git에는 올리지 않습니다.

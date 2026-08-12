# TimeBudget WinForms 폼 기본 틀

GitHub `Documents` 브랜치의 `Docs/자동배치_규칙_상세설계.md`, `Logs/2026-08-11.md`와 제공된 HTML 시안을 바탕으로 만든 화면 골격입니다.

`Prototype-2.1.0V`는 폼과 데이터 계층을 연결하기 전 단계의 프로젝트입니다. Models, DTOs, MySQL 연결 기반과 Repository 코드는 포함하지만 Forms/Ui에서는 SQL이나 Repository를 직접 호출하지 않습니다. 하드코딩 일정, 화면에서만 동작하던 임시 수정·삭제, 가짜 자동배치 결과와 계산 상태는 제거했습니다.

대상 프레임워크는 `.NET 8.0 Windows`입니다.

현재 유지하는 화면 동작은 다음과 같습니다.

- 일정 추가 입력 창과 일정표 선택행 강조
- 메인 달력 및 제외 날짜 달력의 연·월 이동과 선택 강조
- 일정 추가 창의 사용자 정의 카테고리 추가·삭제 요청 이벤트
- 카테고리 색상 선택 창의 스크롤형 목록과 폼 내부 미리보기
- 모든 `DateTimePicker`의 날짜 또는 30분 단위 마우스 휠 조작
- 가용시간과 제외 날짜의 입력 화면

Repository 또는 Service 연결이 필요한 일정 수정·삭제, 미리보기 계산, 자동배치 계산 버튼은 현재 비활성화되어 있습니다.

## 사용자 정의 카테고리

- 기본 카테고리 `PERSONAL`, `WORK`는 비활성화할 수 없습니다.
- 사용자 정의 카테고리는 여러 개의 `CUSTOM` 행으로 저장합니다.
- 삭제 요청은 행을 제거하지 않고 `is_active = FALSE`로 비활성화합니다.
- 같은 이름을 다시 추가하면 기존 `category_id`를 재활성화하고 새 색상을 적용합니다.
- 기존 일정과 자동배치 데이터는 카테고리 비활성화의 영향을 받지 않습니다.

신규 DB는 `SQL/02_create_tables.sql`을 사용합니다. 기존 `OTHER` 구조를 사용하는 DB는 백업 후 `SQL/03_migrate_custom_categories.sql`을 적용합니다. DB 원본 백업은 개인정보와 비밀번호 해시를 포함할 수 있으므로 Git에 올리지 않습니다.

## 실행

Visual Studio에서 `TimeBudget.sln`을 열거나 다음 명령을 실행합니다.

```powershell
dotnet run --project .\TimeBudget\TimeBudget.csproj
```

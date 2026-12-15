# TimeBudget 일정 관리 프로그램

작업량과 마감일을 입력하면 가용시간, 고정 일정, 제외 날짜와 우선순위를 반영해 작업 시간을 자동으로 배치하는 Windows 일정 관리 프로그램입니다. 모블교육센터 1차 팀 프로젝트입니다.

| 항목 | 내용 |
| --- | --- |
| 기간 | 2026.08.10 ~ 2026.08.21 |
| 인원 | 5명 (팀장 이성민) |
| 내 역할 | 팀장 · 일정 데이터 접근 및 화면 연동 |
| 주요 기술 | C#, .NET 8, Windows Forms, MySQL 8, MySqlConnector, GitHub |
| 구조 | Forms → Service → Repository → MySQL |
| 팀 원본 | [Esp3ra/2026-Moble-1st-Team-Project](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/tree/b4b22c9b88eea2f05945319ff02f1ca241b702a1) (발표 기준 `Release-1.1V`) |

## 내가 한 일 (이성민)

| 영역 | 내용 | 근거 |
| --- | --- | --- |
| 데이터 접근 | 제외 날짜·고정 일정·가용시간 설정의 MySQL 조회·저장 Repository | [10e4ee6](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/10e4ee6) |
| 구조 정리 | 화면과 Service 사이의 DTO 계약과 주요 Service 구조 | [3b49bdb](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/3b49bdb) |
| 실행 결과 처리 | 자동배치 일정의 완료·부분완료·미완료 처리와 리뷰 반영 | [8ed15cc](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/8ed15cc), [23f2fd6](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/23f2fd6) |
| 달력·상세 일정 | 메인 달력에서 선택한 날짜의 상세 일정과 완료 상태 표시 | [e3198b5](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/e3198b5) |
| 자동배치 미리보기 | 초기 화면 구현 후 메인 화면 안으로 통합·개선 | [68a9c8e](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/68a9c8e), [08dc042](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/08dc042) |

자세한 내용은 [기여 내역](./docs/CONTRIBUTIONS.md)에 정리했습니다. 위 표 밖의 기능은 팀원들과 함께 만든 결과이며 개인 작업으로 표시하지 않습니다.

## 주요 기능

- 자동 일정과 고정 일정 조회·추가·수정·취소
- 월간 달력, 선택 날짜 상세 일정과 오늘 일정 조회
- 완료·부분완료·미완료 기록
- 평일·주말 가용시간과 제외 날짜 설정
- 사용자 정의 카테고리 관리
- 마감일·우선순위·빈 시간 기반 자동배치
- 자동배치 미리보기와 Transaction 저장
- 사용자별 데이터 조건, 매개변수화 SQL과 잠금 검사

## 실행 방법

처음 설치하는 PC에서는 [Windows 개발 환경 설정](./docs/SETUP_WINDOWS.md)을 먼저 따릅니다.

Visual Studio에서 `TimeBudget.sln`을 열거나 다음 명령을 실행합니다.

```powershell
dotnet run --project .\TimeBudget\TimeBudget.csproj
```

신규 DB는 `SQL/01_create_database.sql`과 `SQL/02_create_tables.sql`만 순서대로 적용합니다.

실제 연결 문자열은 Git에 넣지 않습니다. `TimeBudget/dbsettings.example.json`을 참고하여 다음 중 하나에 설정합니다.

1. `TIMEBUDGET_DB_CONNECTION_STRING` 환경 변수
2. `TIMEBUDGET_DBSETTINGS_PATH`가 가리키는 JSON 파일
3. `%LocalAppData%\TimeBudget\dbsettings.json`

## 팀 프로젝트 이후 개인 개선

이 저장소는 팀 발표 코드(`team-release-1.1` 태그)를 기준으로, 교육 종료 후 개인 개선을 이어가는 곳입니다. 팀 원본 커밋의 저자와 이력은 그대로 보존했습니다. 기능 수를 늘리기보다 기존 자동배치와 DB 동작을 테스트로 증명하는 데 우선순위를 둡니다.

1. 자동배치 핵심 규칙 단위 테스트
2. 사용하지 않는 구형 UI·계산 코드 정리
3. 설명 가능한 재계획 미리보기
4. 일정 등록 전 마감 가능성 검사
5. 재현 가능한 MySQL 환경과 통합 테스트

현재 위 항목은 계획 단계이며 자동화 테스트 프로젝트는 아직 없습니다. 상세 범위는 [ROADMAP.md](./docs/ROADMAP.md)에 있습니다.

## 문서

- [프로그램 구조](./docs/ARCHITECTURE.md)
- [기여 내역](./docs/CONTRIBUTIONS.md)
- [저장소 기준과 이전 기록](./docs/REPOSITORY_HISTORY.md)
- [코드 학습 기록](./docs/study/README.md)

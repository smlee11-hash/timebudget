# TimeBudget — 팀 프로젝트 이후 학습과 개인 개선

> 팀 프로젝트 `Release-1.1V`를 기준으로 기능을 검증하고, 테스트와 리팩터링을 거쳐 단계적으로 발전시키는 개인 학습 브랜치입니다.

## 먼저 읽어주세요

- **팀 원본:** [Esp3ra/2026-Moble-1st-Team-Project · Release](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/tree/b4b22c9b88eea2f05945319ff02f1ca241b702a1)
- **개인 개선 기준:** 팀 결과물 `Release-1.1V`
- **현재 브랜치:** `main`
- 팀 개발 결과와 원본 커밋의 저작자는 기존 Git 이력으로 보존합니다.
- 이 브랜치에서 새로 작성하는 변경만 교육 종료 후의 개인 개선 작업으로 구분합니다.

[내 기여 내역](./docs/CONTRIBUTIONS.md) · [개인 개선 로드맵](./docs/ROADMAP.md) · [Windows 개발 환경](./docs/SETUP_WINDOWS.md) · [프로그램 구조](./docs/ARCHITECTURE.md) · [초보자용 GitHub 작업 방법](./docs/GITHUB_GUIDE.md)

Codex로 작업할 때는 저장소 루트의 [`AGENTS.md`](./AGENTS.md)를 먼저 읽고, Issue 번호와 원하는 범위를 함께 전달합니다.

---

## 프로젝트 소개

TimeBudget은 사용자가 작업량과 마감일을 입력하면 가용시간, 고정 일정, 제외 날짜와 우선순위를 반영해 작업 시간을 자동으로 배치하는 Windows 일정관리 프로그램입니다.

| 항목 | 내용 |
| --- | --- |
| 구분 | 5인 팀 프로젝트 이후 개인 개선 |
| 언어·프레임워크 | C#, .NET 8, Windows Forms |
| 데이터베이스 | MySQL 8, MySqlConnector |
| 기본 구조 | Forms → Service → Repository → MySQL |
| 현재 사용자 구조 | 로그인 없는 로컬 사용자 1명 |
| 개인 개선 상태 | 기준점 정리 완료, 테스트 추가 예정 |

## 주요 기능

- 자동 일정과 고정 일정 조회·추가·수정·취소
- 월간 달력, 선택 날짜 상세 일정과 오늘 일정 조회
- 완료·부분완료·미완료 기록
- 평일·주말 가용시간과 제외 날짜 설정
- 사용자 정의 카테고리 관리
- 마감일·우선순위·빈 시간 기반 자동배치
- 자동배치 미리보기와 Transaction 저장
- 사용자별 데이터 조건, 매개변수화 SQL과 잠금 검사

## 개인 개선 방향

우선순위는 기능 수를 늘리는 것보다 기존 자동배치와 DB 동작을 테스트로 증명하는 데 둡니다.

1. 자동배치 핵심 규칙 단위 테스트
2. 사용하지 않는 구형 UI·계산 코드 정리
3. 설명 가능한 재계획 미리보기
4. 일정 등록 전 마감 가능성 검사
5. 재현 가능한 MySQL 환경과 통합 테스트
6. 이후 API 인증과 공유 캘린더 v2 검토

상세 범위와 완료 조건은 [ROADMAP.md](./docs/ROADMAP.md)에 기록합니다.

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

## 문서 작성 원칙

- 팀 전체 결과와 개인 기여를 분리합니다.
- 커밋·PR·담당 파일로 확인할 수 있는 내용만 개인 기여로 적습니다.
- 계획한 기능을 구현 완료로 표시하지 않습니다.
- 개선 작업은 Issue → 작업 브랜치 → PR → 테스트 → `main` 병합 순서로 진행합니다.

## 이 저장소에서 시작하기

- [현재 작업과 다음 할 일](./docs/HANDOFF.md)
- [전체 코드 학습 순서](./docs/study/README.md)
- [두 컴퓨터에서 작업하는 방법](./docs/GITHUB_GUIDE.md)
- [이전 과정과 팀 기준 버전](./docs/REPOSITORY_HISTORY.md)
- [프로젝트 전체 포트폴리오](https://github.com/smlee11-hash/moble-training-portfolio)

`main`은 확인이 끝난 개인 작업의 기준입니다. 팀 발표 코드는 `team-release-1.1` 태그로 보존합니다. 이 저장소는 GitHub fork 연결이 없는 비공개 개인 저장소이며, 원본 팀원의 후속 변경은 자동으로 가져오지 않습니다.

공부한 내용과 새로 구현한 기능은 구분해서 기록합니다. 현재 자동화 테스트 프로젝트는 없으며, CI 빌드 성공도 테스트 또는 DB 동작 검증 성공을 의미하지 않습니다.

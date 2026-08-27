# TimeBudget 저장소 작업 지침

이 파일은 Codex를 포함한 작업 도구가 이 저장소에서 따라야 할 공통 규칙입니다.

## 작업 전 확인

모든 작업 전에 다음 문서와 현재 작업 Issue를 읽습니다.

1. `README.md`
2. `docs/CONTRIBUTIONS.md`
3. `docs/ROADMAP.md`
4. `docs/GITHUB_GUIDE.md`
5. 현재 작업을 정의한 Issue

- 코드 변경 시 `docs/ARCHITECTURE.md`도 읽습니다.
- 환경·실행·DB 작업 시 `docs/SETUP_WINDOWS.md`도 읽습니다.
- 문서와 코드가 다르면 실제 코드와 검증 결과를 기준으로 차이를 보고하고, 관련 문서도 함께 갱신합니다.

## 프로젝트 기준과 기여 표기

- `Release-1.1V`와 팀 원본 `Release`는 변경하지 않는 팀 프로젝트 기준점입니다.
- 교육 종료 후 개인 개선의 기준 브랜치는 `portfolio-main`입니다.
- 구현은 최신 `portfolio-main`에서 작업 브랜치를 만들고 PR 대상도 `portfolio-main`으로 합니다.
- 팀 커밋의 저자와 Git 이력을 보존합니다. 팀 전체 결과나 다른 팀원의 작업을 개인 작업으로 표현하지 않습니다.
- 개인 기여는 커밋·PR·담당 파일로 확인할 수 있는 내용만 `docs/CONTRIBUTIONS.md`에 기록합니다.
- 코드와 검증 근거가 갖춰지기 전에는 계획 항목을 완료로 표시하지 않습니다.
- 이력을 재작성하거나 강제 Push하지 않습니다.

## 작업 범위와 Git 흐름

- 구현 작업은 **Issue 한 개, 작업 브랜치 한 개, 목적 한 개**를 원칙으로 합니다.
- 시작 전에 목표, 완료 조건, 제외 범위와 확인 방법을 확인합니다. 없다면 먼저 정리합니다.
- Issue에 포함되지 않은 대규모 구조 변경, 새 기능, 의존성 추가 또는 DB 구조 변경으로 범위를 넓히지 않습니다.
- 브랜치 이름과 전체 작업 순서는 `docs/GITHUB_GUIDE.md`를 따릅니다.
- 변경 사항과 실제 실행한 빌드·테스트·수동 확인 결과를 PR에 기록합니다.

## 아키텍처 경계

- 현재 책임 방향인 `Forms → Service → Repository → MySQL`을 유지합니다.
- Form은 입력과 화면 표시를 담당합니다. 새 SQL은 Repository에, 업무 규칙은 Service 또는 테스트 가능한 계산 클래스에 둡니다.
- `ScheduleAllocationCalculator`는 DB를 직접 조회하지 않고 자동배치 계산만 담당합니다.
- `ScheduleAllocationService`는 원본 데이터 조회, 미리보기 생성, 변경 감지와 저장 흐름을 조정합니다.
- `LocalUserContext`를 통한 사용자 범위와 매개변수화 SQL을 유지합니다. 기존 로컬 사용자 경계 밖에 사용자 ID를 새로 하드코딩하지 않습니다.
- 일정 변경과 미래 자동배치 교체에 사용되는 Transaction, 잠금과 원본 지문 검사를 약화하지 않습니다.
- `MainForm`, `ScheduleAllocationCalculator`와 큰 Repository는 위험도가 높은 파일입니다. 작은 단위로 변경하고 구조 변경 전 특성 테스트를 먼저 추가합니다.
- `BuildLegacySchedulesPage`, `BuildLegacyAllocationPage`와 호출 지점이 없는 계산 코드는 정리 후보일 뿐입니다. 참조와 대체 동작을 검증하기 전에는 삭제하지 않습니다.
- 작업과 무관한 WinForms Designer 및 `.resx` 변경을 만들지 않습니다.

## 비밀값과 저장소 위생

- 실제 연결 문자열, 비밀번호, 환경 변수 값, DB 덤프·백업과 개인 데이터를 Commit하거나 출력에 노출하지 않습니다.
- `TimeBudget/dbsettings.json`, `SQL/backups/`, `bin/`, `obj/`, `.vs/`, `*.user`는 Commit하지 않습니다.
- 설정 예시는 `TimeBudget/dbsettings.example.json`에 비밀값이 아닌 자리표시자만 사용합니다.
- 사용자 DB나 공유 DB에 파괴적인 SQL을 실행하지 않습니다. 꼭 필요하면 정확한 대상과 영향을 설명하고 명시적 허가를 받습니다.
- 스키마를 변경하면 관련 SQL과 `docs/SETUP_WINDOWS.md`도 같은 작업에서 갱신합니다.

## 검증

코드 변경 후 저장소 루트에서 최소한 다음을 실행합니다.

```powershell
dotnet restore .\TimeBudget.sln
dotnet build .\TimeBudget.sln --configuration Release --no-restore
```

테스트 프로젝트가 있으면 다음도 실행하고 실제 실행된 테스트 수와 결과를 보고합니다.

```powershell
dotnet test .\TimeBudget.sln --configuration Release --no-build
```

- 테스트 프로젝트가 없으면 빌드 성공을 테스트 성공으로 표현하지 않습니다.
- 로직 변경에는 관련 자동화 테스트를 추가합니다. 추가하지 못했다면 이유와 수동 확인 범위를 남깁니다.
- UI·DB 변경은 빌드만으로 검증됐다고 판단하지 않습니다. 실행하지 못한 검증과 필요한 환경을 결과에 적습니다.
- 오류를 숨기기 위해 테스트를 삭제하거나 검증 조건을 약화하지 않습니다.
- 완료 전 변경 파일, 새 파일, 비밀값 포함 여부와 문서 갱신 필요성을 확인합니다.

## 문서와 포트폴리오 원칙

- 동작, 설치 방법, 구조 또는 작업 방식이 달라지면 관련 문서도 갱신합니다.
- 계획한 기능을 이미 구현한 기능처럼 설명하지 않습니다.
- UI 변경은 가능하면 변경 전·후 화면을 남깁니다.



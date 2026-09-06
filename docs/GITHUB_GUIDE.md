# GitHub와 두 컴퓨터에서 작업하는 방법

## 저장소의 역할

- `smlee11-hash/moble-training-portfolio`: 프로젝트 목차와 대표 성과.
- `smlee11-hash/timebudget`: TimeBudget 코드, 학습 메모, Issue, 개선 PR.
- `main`: 확인이 끝난 개인 작업을 모으는 기준 브랜치.
- `team-release-1.1`: 발표 기준 코드. 태그를 이동·삭제하지 않습니다.
- `upstream`: 팀 원본 참조용 원격. 평소 pull/push 대상은 개인 `origin`입니다.

## 처음 사용하는 컴퓨터

GitHub 계정으로 로그인한 뒤 실행합니다. 같은 폴더가 이미 있으면 다시 clone하지 않습니다.

```powershell
New-Item -ItemType Directory -Path C:\TeamProject1 -Force
Set-Location C:\TeamProject1
git clone https://github.com/smlee11-hash/timebudget.git TimeBudget
git clone https://github.com/smlee11-hash/moble-training-portfolio.git
Set-Location .\TimeBudget
git remote add upstream https://github.com/Esp3ra/2026-Moble-1st-Team-Project.git
```

Codex에는 `C:\TeamProject1\TimeBudget`을 TimeBudget 프로젝트의 기본 폴더로 등록합니다. 포트폴리오 목차는 `C:\TeamProject1\moble-training-portfolio`를 별도 프로젝트로 등록합니다. 상위 폴더 전체를 하나의 코드 저장소로 초기화하지 않습니다.

앱 실행 환경과 DB 설정은 [SETUP_WINDOWS.md](./SETUP_WINDOWS.md)를 따릅니다. Git은 DB 데이터·비밀번호·설치된 SDK·앱 대화를 동기화하지 않습니다.

## 새 작업 시작

1. `git status`로 기존 변경이 없는지 확인합니다. 변경이 있으면 먼저 해당 작업을 정리합니다.
2. `AGENTS.md`와 `docs/HANDOFF.md`, 관련 Issue를 읽습니다.
3. 최신 main에서 목적 하나를 가진 작업 브랜치를 만듭니다.

```powershell
git switch main
git pull --ff-only origin main
git switch -c study/application-flow
```

브랜치 예시: `study/application-flow`, `test/allocation-engine`, `fix/allocation-overlap`, `refactor/domain-core`, `feature/replanning-diff`, `docs/architecture`.

Issue에는 목표, 완료 조건, 제외 범위, 확인 방법을 적습니다. 기존 개선 Issue를 재사용하고 같은 작업을 중복 생성하지 않습니다.

## 학원에서 마치고 집으로 이동하기

1. HANDOFF에 현재 Issue·브랜치·완료한 것·검증·남은 문제·다음 할 일을 적습니다.
2. 변경 파일을 확인한 뒤 필요한 파일만 커밋합니다. 실제 설정·DB 백업·임시 파일은 포함하지 않습니다.
3. 현재 작업 브랜치를 push합니다. 중간 저장이어도 미완료 상태를 정확히 기록하면 됩니다.

```powershell
git status
# 아래는 학습 기록을 바꾼 경우의 예시입니다. 실제 변경 파일을 선택하세요.
git add docs/HANDOFF.md docs/study/README.md
git commit -m "docs: record study progress and next steps"
git push -u origin study/application-flow
```

커밋하지 않은 변경과 stash는 push에 포함되지 않습니다. push 성공 여부를 확인한 뒤 PC를 이동합니다.

## 다른 컴퓨터에서 이어가기

먼저 `git status`가 깨끗한지 확인합니다. `study/application-flow`는 예시이므로 실제 작업 브랜치로 바꿉니다.

```powershell
git fetch origin
```

그 PC에 작업 브랜치가 아직 없다면:

```powershell
git switch --track origin/study/application-flow
```

이미 작업 브랜치가 있다면:

```powershell
git switch study/application-flow
git pull --ff-only
```

이후 HANDOFF를 읽고 이어갑니다. 양쪽 PC에서 따로 진행해 `--ff-only`가 실패하면 강제 push/reset으로 해결하지 말고 양쪽 변경을 비교합니다.

## 작업 완료

- 코드 변경은 restore와 Release build를 확인합니다.
- 테스트 프로젝트가 있을 때 실제 테스트 수와 결과를 기록합니다. 없으면 미실시로 적습니다.
- UI·DB 동작을 실행하지 않았으면 미검증으로 표시합니다.
- PR 대상은 `main`입니다. 변경 이유, 결과, 검증과 미완료 범위를 적습니다.
- CI 결과와 변경 내용을 확인하고 병합합니다. 병합된 작업 브랜치는 다른 PC에 남은 변경이 없는지 확인한 뒤 정리합니다.
- 대표 성과가 생기면 포트폴리오 저장소의 `projects/timebudget.md`에 결과와 근거 PR을 반영합니다.

개인 원격의 main 보호 규칙 제공 여부와 관계없이 이 작업 순서를 지킵니다. 팀 원본에 push하거나 강제 push하지 않습니다.

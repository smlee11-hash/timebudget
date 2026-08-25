# 초보자용 GitHub 작업 방법

이 문서는 TimeBudget 개인 개선 작업을 어디에 기록하고 어떤 순서로 진행하는지 설명합니다.

## 이것만 기억하면 됩니다

| GitHub 기능 | 사용하는 목적 |
| --- | --- |
| README | 프로젝트를 처음 보는 사람에게 설명 |
| Issue | 앞으로 할 작업 한 가지를 기록 |
| Branch | 그 작업만 안전하게 수정 |
| Commit | 변경한 내용을 작은 단위로 저장 |
| Pull Request | 무엇을 바꿨고 어떻게 확인했는지 정리 |
| `portfolio-main` | 확인이 끝난 개인 개선 결과를 모으는 기준 브랜치 |
| Tag | 특정 완성 버전을 고정해서 표시 |

프로젝트 종류를 브랜치로 나누지 않습니다. 브랜치는 곧 `portfolio-main`에 합칠 **하나의 작업**을 위해 사용합니다.

## 건드리지 않을 기준

- `Release-1.1V`: 팀 프로젝트 종료 기준
- 팀 원본 저장소의 `Release`: 원본 링크로만 사용
- `Documents`: 당시 설계·작업 기록 보관

개인 개선은 `portfolio-main`에서 시작합니다.

## 한 작업을 진행하는 순서

### 1. Issue 작성

Issue에는 네 가지만 적습니다.

```markdown
## 목표

## 완료 조건

## 이번 작업에서 하지 않는 것

## 확인 방법
```

### 2. 작업 브랜치 생성

`portfolio-main`을 최신 상태로 받은 뒤 작업에 맞는 브랜치를 만듭니다.

```powershell
git switch portfolio-main
git pull
git switch -c test/allocation-engine
```

이름 예시:

- 새 기능: `feature/replanning-diff`
- 테스트: `test/allocation-engine`
- 버그 수정: `fix/allocation-overlap`
- 코드 정리: `refactor/domain-core`
- 문서: `docs/architecture`
- 개발 환경: `infra/docker-mysql`

### 3. 작은 단위로 Commit

```powershell
git status
git add 변경한파일
git commit -m "test: add allocation deadline cases"
```

한 Commit에는 한 가지 이유의 변경만 넣습니다.

### 4. GitHub에 Push

```powershell
git push -u origin test/allocation-engine
```

### 5. Pull Request 작성

대상 브랜치는 항상 `portfolio-main`인지 확인합니다.

Pull Request에는 다음을 작성합니다.

- 무엇이 문제였는가
- 어떻게 변경했는가
- 어떤 테스트를 실행했는가
- 화면이 바뀌었다면 전후 캡처
- 아직 하지 않은 범위

### 6. 확인 후 병합

- 빌드와 테스트가 성공했는지 확인
- 변경 파일에 `dbsettings.json`, `bin`, `obj`, `.vs`가 없는지 확인
- 병합 후 작업 브랜치는 삭제
- 관련 Issue를 완료 처리

## 상태를 표시하는 방법

[ROADMAP.md](./ROADMAP.md)에서는 다음처럼만 표시합니다.

- `[ ]` 계획
- `[x]` 완료

코드, 테스트와 커밋 링크가 모두 있을 때만 완료로 바꿉니다.

## 피해야 할 것

- `portfolio-main`에 바로 큰 변경 Push
- 여러 기능을 한 브랜치에서 동시에 작업
- 오류를 숨기기 위해 테스트 삭제
- 실제 DB 비밀번호나 백업 파일 Commit
- 팀 결과와 개인 개선을 구분하지 않고 설명
- GitFlow, submodule, 복잡한 Projects 보드를 처음부터 도입

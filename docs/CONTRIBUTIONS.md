# 기여 내역

이 문서는 교육과정 중 완성한 팀 결과물과 교육 종료 후 진행하는 개인 개선을 구분해 기록합니다.

## 기준

- 팀 기준 결과물: `Release-1.1V`
- 팀 원본: [Release 브랜치](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/tree/b4b22c9b88eea2f05945319ff02f1ca241b702a1)
- 설계·작업 문서: [Documents 브랜치](https://github.com/smlee11-hash/2026-Moble-1st-Team-Project/tree/Documents)
- `main`의 후속 변경은 팀 과제 제출물이 아닌 개인 학습·개선 결과입니다.

## 팀 프로젝트 결과

TimeBudget은 5명의 팀원이 함께 완성한 프로젝트입니다.

팀 전체 범위:

- WinForms 일정관리 화면
- MySQL 기반 일정·카테고리·설정 저장
- 자동배치 계산·미리보기·저장
- 완료·부분완료·미완료 처리
- 브랜치·Pull Request·Release 운영

위 항목 전체를 개인 작업으로 주장하지 않습니다.

## 내가 담당한 작업

| 영역 | 담당 내용 | 근거 |
| --- | --- | --- |
| Repository | 제외 날짜·고정 일정·가용시간 설정의 MySQL 조회·저장 | [커밋 10e4ee6](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/10e4ee6) |
| DTO·Service | 화면과 Service 사이의 DTO 계약 및 주요 Service 구조 작성 | [커밋 3b49bdb](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/3b49bdb) |
| 실행 결과 처리 | 자동배치 일정의 완료·부분완료·미완료 처리 및 리뷰 반영 | [8ed15cc](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/8ed15cc), [23f2fd6](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/23f2fd6) |
| 달력·상세 일정 | 메인 달력, 선택 날짜 상세 일정과 완료 상태 흐름 연결 | [커밋 e3198b5](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/e3198b5) |
| 자동배치 미리보기 | 초기 화면 구현 후 인라인 화면으로 통합·개선 | [68a9c8e](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/68a9c8e), [08dc042](https://github.com/Esp3ra/2026-Moble-1st-Team-Project/commit/08dc042) |
| 설계·검토 문서 | Service·DTO·Form 역할, 자동배치 공유 문서와 수정 사항 정리 | [Documents 브랜치](https://github.com/smlee11-hash/2026-Moble-1st-Team-Project/tree/Documents) |

## 주요 학습 내용

- Form → Service → Repository → MySQL 계층 분리
- 매개변수화 SQL과 사용자별 `user_id` 조건
- 여러 DB 변경을 하나의 Transaction으로 처리하는 이유
- Pull Request 리뷰 내용을 재현하고 수정 결과를 확인하는 방법
- 구현 완료와 검증 완료를 구분해 기록하는 방법

## 교육 종료 후 개인 개선

아래 항목은 아직 팀 결과물이 아니며 `main`에서 별도로 진행합니다.

| 상태 | 개선 내용 | 완료 근거 |
| --- | --- | --- |
| 계획 | 자동배치 핵심 규칙 단위 테스트 | 완료 후 PR·테스트 링크 추가 |
| 계획 | 설명 가능한 재계획 미리보기 | 완료 후 PR·화면 링크 추가 |
| 계획 | 일정 등록 전 마감 가능성 검사 | 완료 후 PR·테스트 링크 추가 |
| 계획 | MySQL 통합 테스트와 마이그레이션 관리 | 완료 후 CI·테스트 링크 추가 |
| 장기 계획 | API 인증과 제한된 공유 캘린더 | 설계 확정 후 별도 Issue 추가 |

상태는 `계획 → 진행 중 → 완료` 순서로 변경합니다. 코드, 테스트 결과와 커밋 링크가 모두 있을 때만 완료로 표시합니다.

## 기여 표기 원칙

- 팀 결과와 개인 기여를 분리합니다.
- 근거 링크로 확인할 수 있는 내용만 개인 기여로 적습니다.
- 다른 팀원이 작성하거나 후속 보완한 코드는 내 작업으로 표시하지 않습니다.
- AI 도구를 사용해도 설계 판단과 테스트 결과를 직접 설명할 수 있어야 합니다.

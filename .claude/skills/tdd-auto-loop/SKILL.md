---
name: tdd-auto-loop
description: 이슈 번호(또는 2-5 같은 범위)를 받아 시나리오 → Red → Green → 완료 조건 검증 → Refactor → 커밋을 서브에이전트로 나눠 사람에게 묻지 않고 끝까지 진행한다. Play 확인은 하지 않고 사람이 볼 목록으로 남긴다. 예 - "/tdd-auto-loop 2", "/tdd-auto-loop 2-5", "/tdd-auto-loop attendance 3".
argument-hint: "[기능] <이슈 번호 | 시작-끝>"
disable-model-invocation: true
---

# tdd-auto-loop

이슈 하나를 TDD 사이클 순서로 **사람에게 묻지 않고** 끝까지 진행한다. 단계마다 서브에이전트를 띄워 따로 실행하고, 이 세션은 결과 JSON만 받아 다음 단계를 정한다.

**입력**: `$ARGUMENTS`

## 사이클과 이 Skill이 하는 범위

CLAUDE.md에 「TDD 이슈 사이클」 절이 있으면 그 순서를 따른다. 없으면 아래 순서가 사이클이다.

| 사이클 | 하는 일 | 이 Skill |
| --- | --- | --- |
| 1 | 시나리오 (`/test-scenarios`) | 한다 |
| 2 | Red (`/tdd-red`) | 한다 |
| 3 | Green (`/tdd-green`) | 한다 |
| 4 | 화면 연결 (Manager·UI·씬·프리팹·에셋)과 Play 확인 | **하지 않는다.** 「Play로 확인」 목록으로 남긴다 |
| 5 | 완료 조건 검증 (`ac-verifier`) | 한다 |
| 6 | Refactor (`/tdd-refactor`) | 한다 |
| 7 | 커밋 | 한다 |

실행 순서: **0 사전 점검 → 시나리오 → Red → Green → 검증 → Refactor → 커밋**

## 입력 해석

- `2`: 이슈 하나. 기능은 `Docs/features/*/issues.md` 가운데 그 이슈가 있는 것 하나로 정한다. 둘 이상이면 STOP(기능 모호).
- `2-5`: 2, 3, 4, 5를 차례로 돌린다. **한 이슈가 STOP이면 거기서 멈추고** 뒤 이슈는 돌리지 않는다.
- `attendance 3`, `attendance 2-5`: 앞은 기능 폴더 이름이다.
- 범위가 거꾸로이거나(`5-2`) 숫자가 아니면 STOP(입력 오류).

## 나누어 실행하기

- **이 세션은 코드 본문을 직접 보지 않는다.** `.cs` 파일을 Read·Grep으로 열지 않는다. 코드는 서브에이전트만 본다.
- 이 세션이 직접 하는 일은 이것뿐이다.
  - 0단계 사전 점검 (`issues.md`, `issue-{N}.md` 읽기, `git status`)
  - 서브에이전트 띄우기와 결과 JSON 검사
  - `issue-{N}.md`에 「자율 루프 결과」·「자율 루프 STOP」 절 쓰기
  - `git add`, `git commit`
  - 진행 한 줄과 마지막 보고
- 단계마다 **Task 도구(이 환경에서는 Agent 도구)** 로 새 서브에이전트를 띄운다.
  - 단계끼리 서브에이전트를 이어 쓰지 않는다 (SendMessage로 앞 단계 에이전트에게 다음 일을 시키지 않는다).
  - Unity Editor 하나를 함께 쓰므로 **한 번에 하나씩** 띄운다. `run_in_background: false`로 띄우고 결과를 기다린다.
- 서브에이전트 종류
  - 시나리오·Red·Green·Refactor: `general-purpose`. Skill 파일을 읽고 따르며, Unity Editor MCP로 컴파일과 테스트를 돌린다.
  - 검증: **`ac-verifier`**. Green을 한 서브에이전트와 반드시 다른 서브에이전트다.
- 서브에이전트는 끝날 때 **결과 JSON 한 블록만** 돌려준다.

## 서브에이전트 요청 모양

요청은 이 순서로 쓴다.

1. 할 일: "`.claude/skills/{Skill}/SKILL.md`를 읽고 그 순서를 따른다. `$ARGUMENTS`는 `{기능} {N}`이다." (검증은 `ac-verifier` 에이전트 정의를 따른다.)
2. 그 단계에만 있는 지시 (아래 단계별 절의 "요청에 더할 것")
3. 돌려줄 JSON 모양 (아래 단계별 절의 JSON 예시를 그대로 붙인다)
4. **자율 모드 블록** (아래를 글자 그대로 맨 끝에 붙인다)

```text
[자율 모드]
- 하위 Skill에 있는 "승인을 받을 때까지 멈춘다"는 스스로 통과한다. 보여 줄 내용을 정리했다면 승인된 것으로 보고 다음 순서로 간다.
- 묻지 마라. 모호하면 STOP하고, 추측하지 않는다. STOP이면 status를 "STOP"으로, stop_reason에 무엇이 왜 모호한지 적는다.
- 출력은 정해진 JSON 한 블록만 쓴다. JSON 밖에는 아무 글도 쓰지 않는다. 키 이름과 값의 종류를 바꾸지 않고, 키를 빼거나 더하지 않는다.
```

## 진행 표시

단계가 끝날 때마다 한 줄만 쓴다. 코드나 JSON 내용을 옮겨 적지 않는다.

```text
[이슈 2] 사전 점검 OK
[Scenario] OK (정상 6 / 경계 5 / 예외 4, 이미 동작 1)
[Red] OK (새 테스트 15, 구현 없음 11 / 아직 안 함 3 / 이미 동작 1)
[Green] OK (2번째)
[Verify] OK (EditMode 5/5 충족)
[Refactor] OK (3개 중 3개)
[Commit] OK 1a2b3c4
```

STOP이면 `[Green] STOP(3번 실패)`, `[Red] STOP(그 밖의 실패 2개)`처럼 쓰고 끝낸다.

## JSON 검사와 다시 하기

받은 JSON은 아래를 본다. 하나라도 어긋나면 "모양이 틀림"이다.
- 코드 블록 하나에 JSON 하나만 있다. 파싱된다.
- 그 단계의 예시에 있는 키가 모두 있고, 더한 키가 없다.
- 값의 종류(문자열·숫자·불·배열·`null`)가 예시와 같다. `status`는 `"OK"` 또는 `"STOP"`이다.
- `stage`와 `issue`가 지금 단계와 이슈 번호다.

다시 하기 규칙
- **Green**: 결과가 STOP이 아닌데 실패가 남았거나 모양이 틀리면 새 서브에이전트로 다시 한다. 처음을 포함해 **최대 3번**. 3번째도 안 되면 STOP(3번 실패).
- **그 밖의 단계**: 모양이 틀리면 새 서브에이전트로 **1번** 다시 한다. 또 틀리면 STOP(JSON 모양 오류).
- 서브에이전트가 `status: "STOP"`을 돌려주면 다시 하지 않고 STOP이다. (Green의 STOP도 테스트 수정·시그니처 변경 때문이면 다시 하지 않는다.)

## 0단계. 사전 점검

이 세션이 직접 한다. 하나라도 어긋나면 STOP.

- `Docs/features/{기능}/issues.md`에 `## 이슈 {N}.` 절이 있다.
- 그 절에 `### 완료 조건`이 있고 Given-When-Then 조건이 하나 이상 있다.
- `git status --short`가 비어 있다 (커밋하지 않은 변경이 없다).
- 범위로 돌릴 때는 앞 이슈를 커밋한 뒤에 다음 이슈의 사전 점검을 한다.

## 1단계. 시나리오

- Skill: `test-scenarios`

**요청에 더할 것**
- 시그니처와 시나리오 두 번의 승인을 모두 스스로 통과하고, `issue-{N}.md`의 두 절 제목에 `(승인됨)`을 붙인다.
- 이미 있는 코드가 그대로 만족하는 시나리오(예: 앞 이슈에서 만든 상수)는 줄 끝에 ` (이미 동작)`을 붙인다. 확실할 때만 붙인다.
- EditMode로 확인할 완료 조건과 「Play로 확인」 완료 조건의 수를 센다.

**JSON**
```json
{
  "stage": "scenario",
  "issue": 2,
  "feature": "attendance",
  "status": "OK",
  "stop_reason": null,
  "editmode_criteria": 5,
  "scenarios": { "normal": 6, "boundary": 5, "exception": 4 },
  "already_working": ["Attendance.SlotCount — 읽으면 7이다"],
  "uncovered_criteria": [],
  "play_criteria": ["Given 열린 출석 팝업, When ClaimButton을 누르면, Then 1일차 칸이 Done이 된다."],
  "files": ["Docs/features/attendance/issue-2.md"]
}
```

**다음 단계**
- `editmode_criteria`가 0이면 Red와 Green을 건너뛰고 검증으로 간다. 진행 줄은 `[Red] 건너뜀(EditMode 완료 조건 없음)`, `[Green] 건너뜀`이다. EditMode 조건이 없으므로 그 이슈의 완료 조건은 모두 「Play로 확인」 목록에 남는다.

**STOP**
- `editmode_criteria`가 1 이상인데 시나리오 합이 5개보다 적다.
- `uncovered_criteria`가 비어 있지 않다 (시나리오가 없는 EditMode 완료 조건이 있다).
- 시그니처를 정하다 `issues.md`·`prd.md`·`spec.md`와 어긋나는 곳을 찾았다.
- 앞 이슈의 승인된 시그니처를 바꿔야 한다.
- 규칙이 모호해 시그니처나 기대값을 정할 수 없다.

## 2단계. Red

- Skill: `tdd-red`

**요청에 더할 것**
- 새 테스트의 실패를 이유별로 세어 나눈다.
  - `not_implemented`: **구현이 없어서**. stub의 `NotImplementedException`.
  - `behavior_missing`: **있는 코드가 아직 그 일을 하지 않아서**. 앞 이슈에서 만든 코드에 이번 이슈의 동작이 없어 `Assert`가 실패한다. 기대값이 시나리오·시그니처와 맞을 때만 여기에 센다.
  - `other`: **그 밖**. 컴파일 오류, 테스트 준비 코드의 예외(`NullReferenceException` 등), 시나리오·시그니처와 맞지 않는 잘못된 `Assert`. 이유를 `other_failures`에 적는다.
- 처음부터 통과한 새 테스트는 `issue-{N}.md`에서 ` (이미 동작)`이 붙은 시나리오인지 본다. 붙어 있으면 `passed_marked`, 아니면 `passed_unmarked`에 적는다.
- 하위 Skill이 "다른 이유의 실패는 테스트를 고쳐 다시 돌린다"고 하는 순서는 그대로 하되, 고친 뒤에도 남은 것만 `other`로 센다.

**JSON**
```json
{
  "stage": "red",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "new_tests": 15,
  "failed": { "not_implemented": 11, "behavior_missing": 3, "other": 0 },
  "other_failures": [],
  "passed_marked": ["SlotCount는_7이다"],
  "passed_unmarked": [],
  "existing_tests": { "total": 60, "passed": 60 },
  "compile": "ok",
  "files": [
    "Assets/01_Script/OutGame/Attendance/4.Domain/Attendance.cs",
    "Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs"
  ]
}
```

`other_failures`의 원소 모양: `{ "test": "테스트_이름", "reason": "NullReferenceException: 준비 단계에서 표가 null" }`

**STOP**
- `failed.other`가 1 이상이다.
- `passed_unmarked`가 비어 있지 않다.
- `existing_tests.passed`가 `existing_tests.total`보다 작다 (기존 테스트가 깨졌다).
- `compile`이 `"ok"`가 아니다.
- `new_tests`가 시나리오 수(1단계 `scenarios` 합)와 다르다.
- Unity Editor에 연결할 수 없어 테스트를 돌리지 못했다.

## 3단계. Green

- Skill: `tdd-green`
- 다시 할 때는 새 서브에이전트에게 `attempt`(2 또는 3)와 앞 시도의 `stop_reason`·남은 실패 테스트 이름만 넘긴다.

**요청에 더할 것**
- 테스트 파일을 고치지 않는다. 테스트를 고쳐야만 통과한다고 판단되면 고치지 말고 `needs_test_change`에 테스트 이름과 이유를 적고 STOP한다.
- 시그니처를 바꿔야만 통과한다고 판단되면 바꾸지 말고 STOP한다.
- Manager·UI·씬·프리팹·에셋은 만들지 않는다 (하위 Skill 제약 그대로).

**JSON**
```json
{
  "stage": "green",
  "issue": 2,
  "attempt": 1,
  "status": "OK",
  "stop_reason": null,
  "before_failed": 14,
  "after_failed": 0,
  "total": 75,
  "passed": 75,
  "regressions": [],
  "needs_test_change": [],
  "test_files_modified": false,
  "signature_changed": false,
  "unchecked_scenarios": [],
  "remaining_not_implemented": [],
  "lint": "ok",
  "files": ["Assets/01_Script/OutGame/Attendance/4.Domain/Attendance.cs", "Docs/features/attendance/issue-2.md"]
}
```

`needs_test_change`의 원소 모양: `{ "test": "테스트_이름", "reason": "기대값이 시그니처의 실패하는 경우 표와 다르다" }`

**다시 하기**: `status`가 `"OK"`인데 `after_failed`가 0이 아니거나 `passed`가 `total`보다 작거나, 모양이 틀리면 다시 한다 (최대 3번).

**STOP**
- 3번 해도 `after_failed`가 0이 되지 않는다 → `[Green] STOP(3번 실패)`
- `needs_test_change`가 비어 있지 않다 → 테스트를 고쳐야 통과한다
- `test_files_modified`가 `true`다
- `signature_changed`가 `true`다
- `regressions`가 비어 있지 않은 채로 끝났다
- `unchecked_scenarios`가 비어 있지 않다 (테스트가 없거나 이름이 맞지 않는 시나리오)
- `lint`가 `"ok"`가 아니다

## 4단계. 완료 조건 검증

- 에이전트: **`ac-verifier`** (Green을 한 서브에이전트에게 맡기지 않는다)
- 요청: "`{기능} {N}` 이슈의 완료 조건을 검증한다." 다음에 아래 JSON 모양과 자율 모드 블록을 붙인다.

**요청에 더할 것**
- 이 루프는 화면 연결(Manager·UI·씬·프리팹)을 하지 않는다. 「Play로 확인」 조건은 판정하지 않고, 사람이 Play에서 볼 것만 `how_to_check`에 적는다. 동작을 만드는 코드가 아직 없으면 `code_exists`를 `false`로 둔다.
- EditMode 조건의 `verdict`는 `"met"`, `"partial"`, `"unmet"` 가운데 하나다.

**JSON**
```json
{
  "stage": "verify",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "editmode": [
    {
      "criterion": "Given 받은 적 없는 출석, When 오늘 받으면, Then 1일차가 Done이 된다.",
      "verdict": "met",
      "evidence": "AttendanceTests.오늘_처음_받으면_1일차가_Done이다, Attendance.cs:42",
      "missing": ""
    }
  ],
  "play": [
    {
      "criterion": "Given 열린 출석 팝업, When ClaimButton을 누르면, Then 1일차 칸이 Done이 된다.",
      "code_exists": false,
      "how_to_check": "GameScene에서 출석 팝업을 열고 ClaimButton을 누른다 → 1일차 칸에 Check가 켜진다"
    }
  ],
  "suggested_scenarios": ["- [ ] [경계] Attendance.TryClaim — 같은 날 두 번 받으면 false다"]
}
```

**STOP**
- `editmode`에 `"partial"`이나 `"unmet"`이 하나라도 있다 → 완료 조건이 충족되지 않았다. `stop_reason`에 조건과 `missing`을 적는다.
- `editmode`의 수가 1단계 `editmode_criteria`와 다르다.

`suggested_scenarios`는 STOP 이유가 아니다. 결과 절과 마지막 보고에 옮겨 적는다.

## 5단계. Refactor

- Skill: `tdd-refactor`

**요청에 더할 것**
- 고칠 목록의 승인은 스스로 통과하고, 목록의 항목을 **모두** 승인된 것으로 본다.
- 단, "씬 연결 영향", "시그니처 변경 제안", "기획 값이 코드에 있음"으로 분류된 것은 고치지 않고 `out_of_scope`에 적는다.
- 고칠 것이 없으면 `planned`와 `done`을 0으로 돌려준다.

**JSON**
```json
{
  "stage": "refactor",
  "issue": 2,
  "status": "OK",
  "stop_reason": null,
  "planned": 3,
  "done": 3,
  "skipped": [],
  "out_of_scope": ["UI_AttendancePopup의 _slots null 처리 (새 검사가 필요)"],
  "total": 75,
  "passed": 75,
  "test_files_modified": false,
  "lint": "ok",
  "files": ["Assets/01_Script/OutGame/Attendance/4.Domain/Attendance.cs"]
}
```

`skipped`의 원소 모양: `{ "item": "Validate 반복문 분리", "reason": "3번 시도 모두 AttendanceTests 2개가 깨져 되돌림" }`

**STOP**
- `passed`가 `total`보다 작다 (리팩터 뒤 테스트가 깨졌다).
- `test_files_modified`가 `true`다.
- `lint`가 `"ok"`가 아니다.

`skipped`는 STOP 이유가 아니다 (하위 Skill이 되돌린 뒤 테스트가 통과한 상태다). 결과 절에 적는다.

## 6단계. 커밋

이 세션이 직접 한다.

1. `issue-{N}.md` 끝에 「자율 루프 결과」 절을 쓴다 (아래 "끝날 때" 모양).
2. 커밋할 파일을 정한다: 단계별 JSON `files`의 합집합 + `Docs/features/{기능}/issue-{N}.md`.
3. `git status --short`와 비교한다.
   - 합집합에 있는 파일과, 그 파일의 `.meta`(새로 만든 `.cs`·폴더의 `.meta`)만 `git add`한다. `git add -A`나 `git add .`는 쓰지 않는다.
   - 합집합에 없는데 바뀐 파일(예: Play 없이도 바뀐 글꼴 에셋)은 add하지 않고 보고에 적는다.
4. 메시지: `feat: {기능 한국어 이름} 이슈 {N} {이슈 제목}`. 예: `feat: 출석 이슈 2 오늘의 출석 보상 받기`
   - 기능 한국어 이름과 이슈 제목은 `issues.md`에서 읽는다.
   - Claude 협력 표시(`Co-Authored-By` 등)는 넣지 않는다 (CLAUDE.md).
5. 커밋 훅(pre-commit 서식, commit-msg 형식)이 실패하면 STOP(커밋 실패)이고 훅을 건너뛰지 않는다.
6. 푸시는 하지 않는다.

## STOP일 때

1. 진행 한 줄을 `[단계] STOP(이유)`로 쓴다.
2. `Docs/features/{기능}/issue-{N}.md` 끝에 아래 절을 더한다. 이미 있으면 그 아래에 이어 쓴다.

```markdown
## 자율 루프 STOP

- 때: 2026-12-08
- 단계: Green
- 이유: 3번 해도 실패 2개가 남음 — AttendanceTests.다음_날_받으면_2일차가_Done이다 (기대 Done, 실제 Wait)
- 끝낸 단계: 시나리오 OK, Red OK
- 커밋: 하지 않음. 바뀐 파일은 작업 트리에 그대로 남아 있다.
```

3. 사람에게 묻지 않고 끝낸다. 범위로 돌리던 중이면 뒤 이슈도 돌리지 않는다.
4. 커밋하지 않으므로 `4.Domain` 변경이 남아 있을 수 있다. Stop 훅(`.claude/hooks/domain-tests.sh`)이 실패한 테스트를 알리는 것은 예상된 일이다. 그 알림을 보고 고치러 들어가지 않는다.

## 끝날 때

이슈마다 `issue-{N}.md` 끝에 「자율 루프 결과」 절을 남기고(커밋에 함께 들어간다), 마지막 보고에도 같은 내용을 쓴다.

```markdown
## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 6 / 경계 5 / 예외 4, 이미 동작 1 |
| Red | OK | 새 테스트 15: 구현 없음 11, 아직 안 함 3, 이미 동작 1 |
| Green | OK | 2번째 시도, 75/75 통과 |
| 검증 | OK | EditMode 완료 조건 5/5 충족 |
| Refactor | OK | 3개 중 3개, 건너뜀 0 |

### 사람이 Play로 볼 것

- [ ] Given 열린 출석 팝업, When ClaimButton을 누르면, Then 1일차 칸이 Done이 된다.
  - 볼 것: GameScene에서 출석 팝업을 열고 ClaimButton을 누른다 → 1일차 칸에 Check가 켜진다
  - 코드: 아직 없음 (화면 연결 필요)

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [경계] Attendance.TryClaim — 같은 날 두 번 받으면 false다

### 범위 밖에서 찾은 것 (Refactor)

- UI_AttendancePopup의 _slots null 처리 (새 검사가 필요)
```

- 「사람이 Play로 볼 것」은 검증 JSON의 `play`에서 옮긴다. `code_exists`가 `false`인 조건은 화면 연결(사이클 4단계)을 사람이 해야 한다고 적는다.
- Red·Green을 건너뛴 이슈는 그 이슈의 완료 조건 전체가 이 목록에 들어간다.

마지막 보고는 이슈마다 위 표와 커밋 해시를 보이고, 범위로 돌렸으면 맨 위에 `이슈 2 OK, 이슈 3 OK, 이슈 4 STOP(Verify)`처럼 한 줄로 요약한다. 커밋하지 않은 남은 변경이 있으면 파일 이름을 적는다.

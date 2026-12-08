---
name: tdd-auto-loop
description: 이슈 번호(또는 2-5 같은 범위)를 받아 시나리오 → Red → Green → 화면 연결 → Play 확인 → 완료 조건 검증 → Refactor → 커밋을 서브에이전트로 나눠 사람에게 묻지 않고 끝까지 진행한다. 화면 연결과 Play 확인도 서브에이전트가 Unity Editor MCP로 하고, Editor에서 재현할 수 없는 조건만 사람이 볼 목록으로 남긴다. 예 - "/tdd-auto-loop 2", "/tdd-auto-loop 2-5", "/tdd-auto-loop attendance 3".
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
| 4 | 화면 연결 (Manager·UseCase·UI·씬·프리팹·에셋)과 Play 확인 | 한다. **화면 연결 에이전트**와 **Play 확인 에이전트**가 나눠 한다 |
| 5 | 완료 조건 검증 (`ac-verifier`) | 한다. EditMode 조건과 「Play로 확인」 조건을 모두 판정한다 |
| 6 | Refactor (`/tdd-refactor`) | 한다 |
| 7 | 커밋 | 한다 |

실행 순서: **0 사전 점검 → 시나리오 → Red → Green → 화면 연결 → Play 확인 → 검증 → Refactor → 커밋**

사람에게 남기는 것은 Editor Play로 재현할 수 없는 조건(기기 빌드, 백그라운드 전환 등)뿐이다.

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
  - `issue-{N}.md`에 「자율 루프 결과」·「자율 루프 STOP」 절 쓰기, 3절 「Play로 확인」 체크박스 체크
  - `git add`, `git commit`
  - 진행 한 줄과 마지막 보고
- 단계마다 **Task 도구(이 환경에서는 Agent 도구)** 로 새 서브에이전트를 띄운다.
  - 단계끼리 서브에이전트를 이어 쓰지 않는다 (SendMessage로 앞 단계 에이전트에게 다음 일을 시키지 않는다).
  - Unity Editor 하나를 함께 쓰므로 **한 번에 하나씩** 띄운다. `run_in_background: false`로 띄우고 결과를 기다린다.
- 서브에이전트 종류
  - 시나리오·Red·Green·화면 연결·Play 확인·Refactor: `general-purpose`. Skill 파일이나 이 문서의 지시를 따르며, Unity Editor MCP로 컴파일·테스트·씬 편집·Play를 한다.
  - 검증: **`ac-verifier`**.
  - 서로 다른 눈으로 보도록 **화면 연결과 Play 확인은 다른 서브에이전트**, **Green·화면 연결과 검증도 다른 서브에이전트**다.
- 서브에이전트는 끝날 때 **결과 JSON 한 블록만** 돌려준다.

## 서브에이전트 요청 모양

요청은 이 순서로 쓴다.

1. 할 일
   - Skill이 있는 단계: "`.claude/skills/{Skill}/SKILL.md`를 읽고 그 순서를 따른다. `$ARGUMENTS`는 `{기능} {N}`이다."
   - 화면 연결·Play 확인: "`.claude/skills/tdd-auto-loop/SKILL.md`의 「{4단계. 화면 연결 | 5단계. Play 확인}」 절을 읽고 그 순서를 따른다. 기능은 `{기능}`, 이슈는 `{N}`이다."
   - 검증: `ac-verifier` 에이전트 정의를 따른다.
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
[Wire] OK (스크립트 3 / 에셋 2)
[Play] OK (통과 4 / 재현 불가 1)
[Verify] OK (EditMode 5/5, Play 4/4 충족)
[Refactor] OK (3개 중 3개)
[Commit] OK 1a2b3c4, 5d6e7f8
```

STOP이면 `[Green] STOP(3번 실패)`, `[Play] STOP(3번 실패)`처럼 쓰고 끝낸다. 다시 하는 중이면 `[Wire] 다시 (2번째, Play 실패 1개)`처럼 쓴다.

## JSON 검사와 다시 하기

받은 JSON은 아래를 본다. 하나라도 어긋나면 "모양이 틀림"이다.
- 코드 블록 하나에 JSON 하나만 있다. 파싱된다.
- 그 단계의 예시에 있는 키가 모두 있고, 더한 키가 없다.
- 값의 종류(문자열·숫자·불·배열·`null`)가 예시와 같다. `status`는 `"OK"` 또는 `"STOP"`이다.
- `stage`와 `issue`가 지금 단계와 이슈 번호다.

다시 하기 규칙
- **Green**: 결과가 STOP이 아닌데 실패가 남았거나 모양이 틀리면 새 서브에이전트로 다시 한다. 처음을 포함해 **최대 3번**. 3번째도 안 되면 STOP(3번 실패).
- **화면 연결 + Play 확인**: 둘을 한 바퀴로 센다. Play 확인에 `"fail"`이 있으면 새 화면 연결 서브에이전트에게 실패 내용을 넘겨 고치게 하고, 새 Play 확인 서브에이전트로 다시 본다. 처음을 포함해 **최대 3바퀴**. 3바퀴째도 `"fail"`이 남으면 STOP(3번 실패).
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
- `editmode_criteria`가 0이면 Red와 Green을 건너뛰고 화면 연결로 간다. 진행 줄은 `[Red] 건너뜀(EditMode 완료 조건 없음)`, `[Green] 건너뜀`이다.
- `play_criteria`가 비어 있으면 화면 연결과 Play 확인을 건너뛰고 검증으로 간다. 진행 줄은 `[Wire] 건너뜀(Play 완료 조건 없음)`, `[Play] 건너뜀`이다.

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
- Manager·UI·씬·프리팹·에셋은 만들지 않는다 (하위 Skill 제약 그대로). 이것은 4단계 화면 연결이 한다.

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

## 4단계. 화면 연결

- 에이전트: `general-purpose` (Skill 파일 없음. 이 절이 순서다)
- 사람이 하던 사이클 4단계의 앞부분(코드와 씬·프리팹·에셋 연결)을 맡는다. Play로 확인하는 일은 하지 않는다 (5단계가 한다).
- 다시 하는 바퀴면 요청에 `round`(2 또는 3)와 앞 바퀴 Play 확인 JSON의 `"fail"` 항목(`criterion`, `observed`, `reason`)만 넘긴다.

**순서** (요청에 이 순서를 그대로 넣는다)
1. 읽는다: `CLAUDE.md`, 바꿀 코드에 맞는 `.claude/rules/outgame.md`·`.claude/rules/ingame.md`, `Docs/features/{기능}/issues.md`의 그 이슈 절(만드는 것, 완료 조건), `issue-{N}.md`의 1절 시그니처와 3절 「Play로 확인」.
2. 3절의 조건마다 필요한 Manager·UseCase·UI·Repository 코드를 만든다. 승인된 시그니처와 규칙 문서의 계층·참조 방향을 따른다.
3. 씬·프리팹·에셋 연결은 **Unity Editor MCP로** 한다 (`.unity`·`.prefab`·`.asset` YAML을 손으로 고치지 않는다). 컴포넌트를 붙이고 `[SerializeField]` 칸을 채우고, 버튼 `onClick`은 코드에서 구독한다. 새 오브젝트는 CLAUDE.md의 Hierarchy 묶음 아래에 둔다. 끝나면 씬과 프리팹을 저장한다.
4. 컴파일하고 Console에 컴파일 오류가 없는지 본다. EditMode 테스트를 모두 돌린다.
5. `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 돌린다. 걸리면 고친 뒤 다시 돌린다.

**요청에 더할 것**
- 3절 조건을 만족시키는 데 필요한 것만 만든다. 요청에 없는 기능, 다음 이슈의 동작은 넣지 않는다.
- 제공된 UI 프리팹과 그 자식 이름을 그대로 쓴다. 코드로 UI를 새로 만들지 않는다. 프리팹에 필요한 자식이 없으면 만들지 말고 STOP한다.
- 테스트 파일과 `4.Domain` 코드를 고치지 않는다. Domain에 동작이 모자라거나 시그니처를 바꿔야만 연결할 수 있으면 고치지 말고 STOP한다.
- `04_Animation`, `Plugins`는 고치지 않는다.
- 3절 조건 가운데 코드나 연결을 만들지 못한 것은 `unwired_criteria`에 이유와 함께 적는다.
- `files`는 스크립트(`.cs`)와 문서, `asset_files`는 씬·프리팹·`07_Data` 에셋 등 나머지로 나눠 적는다. `.meta`는 적지 않는다.
- `asset_summary`는 커밋 메시지에 쓸 한 줄이다 (예: `GameScene 출석 팝업에 받기 버튼 연결`).

**JSON**
```json
{
  "stage": "wire",
  "issue": 2,
  "round": 1,
  "status": "OK",
  "stop_reason": null,
  "files": [
    "Assets/01_Script/OutGame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs",
    "Assets/01_Script/OutGame/Attendance/3.Manager/AttendanceManager.cs",
    "Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs"
  ],
  "asset_files": ["Assets/00_Scene/GameScene.unity"],
  "asset_summary": "GameScene 출석 팝업에 받기 버튼 연결",
  "unwired_criteria": [],
  "test_files_modified": false,
  "domain_changed": false,
  "signature_changed": false,
  "compile": "ok",
  "total": 90,
  "passed": 90,
  "lint": "ok"
}
```

`unwired_criteria`의 원소 모양: `{ "criterion": "Given …, When …, Then …", "reason": "UI_AttendancePopup 프리팹에 RedDot 자식이 없다" }`

**STOP**
- `unwired_criteria`가 비어 있지 않다.
- `test_files_modified`, `domain_changed`, `signature_changed` 가운데 하나라도 `true`다.
- `compile`이 `"ok"`가 아니다.
- `passed`가 `total`보다 작다 (화면 연결 뒤 테스트가 깨졌다).
- `lint`가 `"ok"`가 아니다.
- Unity Editor에 연결할 수 없다.

## 5단계. Play 확인

- 에이전트: `general-purpose`. **4단계를 한 서브에이전트와 다른** 새 서브에이전트다.
- 사람이 하던 사이클 4단계의 뒷부분(Play에서 눌러 보고 눈으로 보기)을 맡는다. **코드·씬·프리팹·에셋은 고치지 않는다.** 문제가 보이면 고치지 말고 `"fail"`로 알린다.
- 요청에 4단계 JSON의 `files`·`asset_files`를 넘긴다.

**순서** (요청에 이 순서를 그대로 넣는다)
1. 읽는다: `issue-{N}.md` 3절 「Play로 확인」, `Docs/features/{기능}/issues.md`의 맨 앞 설명(날짜 바꾸는 법 등)과 그 이슈 절.
2. `git status --short`를 적어 둔다 (Play 전 상태). Console을 비운다.
3. 조건마다 차례로 한다.
   1. **Given 준비**: 빌드 설정 0번인 `LoginScene`에서 Play를 시작하고, 상태가 깨끗해야 하는 조건이면 새 테스트 계정(`autoloop-{yyyyMMddHHmmss}@test.com`)으로 회원가입해 로그인한다. PlayerPrefs를 고쳐야 하는 조건(예: 마지막 수령 날짜를 어제로)이면 Play를 멈춘 상태에서 고치고, 원래 값을 적어 둔다.
   2. **When 동작**: 버튼 누르기는 대상 RectTransform의 화면 좌표를 구해 `simulate_pointer`로 실제 입력을 넣는다. `Button.onClick.Invoke()`처럼 코드로 부르지 않는다 (레이캐스트가 막힌 것을 놓친다).
   3. **Then 확인**: 조건 문장의 값을 직접 읽는다 (TMP 텍스트, `Button.interactable`, 오브젝트 활성 여부, 재화 값 등). `game_view`로 화면을 찍어 `Recordings/tdd-auto-loop/{기능}-issue-{N}/{조건 번호}.png`에 저장한다 (`Recordings/`는 git에서 빠진 폴더다). Console의 오류와 예외를 읽는다.
   4. 다음 조건으로 가기 전에 필요하면 Play를 멈춘다.
4. 끝나면 Play를 멈추고, 고친 PlayerPrefs를 원래 값으로 되돌린다.
5. `git status --short`를 다시 보고, Play 전에는 바뀌지 않았는데 지금 바뀐 파일(예: Play 중에 바뀐 TMP 글꼴 에셋)은 `git restore`로 되돌린 뒤 `reverted_side_effects`에 적는다. Play 전에 이미 바뀌어 있던 파일은 건드리지 않는다.

**요청에 더할 것**
- 각 조건의 `result`는 `"pass"`, `"fail"`, `"not_reproducible"` 가운데 하나다.
  - `"pass"`: Then의 값을 모두 직접 읽어 맞았다.
  - `"fail"`: 하나라도 다르거나, 예상하지 않은 예외가 났다. `observed`에 실제 값, `reason`에 무엇이 다른지 적는다.
  - `"not_reproducible"`: Editor Play로 재현할 수 없다 (기기 빌드에서 확인한다고 적힌 조건, 백그라운드 전환 등). `reason`에 왜인지, `steps`에 사람이 기기에서 할 순서를 적는다. 재현하기 귀찮거나 어렵다는 이유로 쓰지 않는다.
- 조건이 "Console에 예외가 남는다"처럼 오류를 기대하면 그 오류는 `console_errors`에 넣지 않는다. `console_errors`에는 어느 조건도 기대하지 않은 오류·예외만 적는다.
- `play`의 수와 순서는 3절의 조건과 같다.

**JSON**
```json
{
  "stage": "play",
  "issue": 2,
  "round": 1,
  "status": "OK",
  "stop_reason": null,
  "play": [
    {
      "criterion": "Given 1일차가 Ready인 팝업, When ClaimButton을 누르면, Then 젬이 10 늘고 1일차 칸이 Done이 된다.",
      "result": "pass",
      "steps": "LoginScene에서 새 계정으로 회원가입 → GameScene AttendanceButton 클릭 → ClaimButton 클릭",
      "observed": "GemPill 0 → 10, Slot1 DoneCover·Check 활성, ClaimButton.interactable = false, MessageText = \"내일 다시 오세요.\"",
      "screenshot": "Recordings/tdd-auto-loop/attendance-issue-2/2.png",
      "reason": ""
    }
  ],
  "console_errors": [],
  "playerprefs_restored": true,
  "reverted_side_effects": ["Assets/06_Font/LilitaOne SDF.asset"]
}
```

**다음 단계**
- `play`에 `"fail"`이 있으면 4단계로 돌아가 다음 바퀴를 돈다 (위 「다시 하기 규칙」, 최대 3바퀴). `console_errors`가 비어 있지 않을 때도 같다.

**STOP**
- 3바퀴째에도 `"fail"`이 있거나 `console_errors`가 비어 있지 않다 → `[Play] STOP(3번 실패)`
- `play`의 수가 1단계 `play_criteria`의 수와 다르다.
- Unity Editor에 연결할 수 없거나 Play를 시작할 수 없다.
- 실제 입력으로 버튼을 누를 수 없다 (좌표를 구할 수 없는 등 환경 문제).

`playerprefs_restored`가 `false`면 STOP 이유는 아니지만 마지막 보고에 어떤 키가 남았는지 적는다.

## 6단계. 완료 조건 검증

- 에이전트: **`ac-verifier`** (Green·화면 연결·Play 확인을 한 서브에이전트에게 맡기지 않는다)
- 요청: "`{기능} {N}` 이슈의 완료 조건을 검증한다." 다음에 5단계 JSON의 `play` 배열, 아래 지시, JSON 모양, 자율 모드 블록을 붙인다.

**요청에 더할 것**
- EditMode 조건과 「Play로 확인」 조건을 모두 판정한다. 판정은 `"met"`, `"partial"`, `"unmet"` 가운데 하나이고, Play 조건은 `"not_reproducible"`도 쓸 수 있다.
- Play 조건은 넘겨받은 Play 확인 결과를 그대로 믿지 않는다. 아래를 모두 본다.
  - 동작을 만드는 코드가 있고 씬·프리팹에 연결되어 있는가 (에이전트 정의 3절)
  - `observed`가 Then의 값을 **모두** 보았는가. 일부만 보았으면 `"partial"`이다
  - `screenshot`을 Read로 열어 `observed`와 화면이 맞는가
- Play 확인의 `result`가 `"not_reproducible"`이면 그 이유가 맞는지 보고, 맞으면 `"not_reproducible"`로 두고 `how_to_check`에 사람이 볼 순서를 적는다. Editor에서 재현할 수 있는 조건이면 `"unmet"`이다.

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
      "criterion": "Given 1일차가 Ready인 팝업, When ClaimButton을 누르면, Then 젬이 10 늘고 1일차 칸이 Done이 된다.",
      "verdict": "met",
      "evidence": "UI_AttendancePopup.cs:58 ClaimButton 구독, GameScene.unity의 _claimButton 연결, Recordings/tdd-auto-loop/attendance-issue-2/2.png",
      "missing": "",
      "how_to_check": ""
    }
  ],
  "suggested_scenarios": ["- [ ] [경계] Attendance.TryClaim — 같은 날 두 번 받으면 false다"]
}
```

**STOP**
- `editmode`나 `play`에 `"partial"`이나 `"unmet"`이 하나라도 있다 → 완료 조건이 충족되지 않았다. `stop_reason`에 조건과 `missing`을 적는다.
- `editmode`의 수가 1단계 `editmode_criteria`와 다르다.
- `play`의 수가 1단계 `play_criteria`의 수와 다르다.

`suggested_scenarios`는 STOP 이유가 아니다. 결과 절과 마지막 보고에 옮겨 적는다.

검증이 끝나면 이 세션이 `issue-{N}.md` 3절에서 `"met"`인 조건의 체크박스를 `- [x]`로 바꾼다. `"not_reproducible"`인 조건은 그대로 둔다.

## 7단계. Refactor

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

**다음 단계**
- Refactor의 `files`에 4단계 `files`(화면 연결 스크립트)와 겹치는 파일이 있으면, 새 Play 확인 서브에이전트로 5단계를 **한 번 더** 돌린다. 이때는 다시 하기 바퀴를 돌지 않는다. `"fail"`이나 `console_errors`가 나오면 STOP(Refactor 뒤 Play 실패)이다. 진행 줄은 `[Play] OK (Refactor 뒤 다시 확인)`이다.

**STOP**
- `passed`가 `total`보다 작다 (리팩터 뒤 테스트가 깨졌다).
- `test_files_modified`가 `true`다.
- `lint`가 `"ok"`가 아니다.

`skipped`는 STOP 이유가 아니다 (하위 Skill이 되돌린 뒤 테스트가 통과한 상태다). 결과 절에 적는다.

## 8단계. 커밋

이 세션이 직접 한다. CLAUDE.md대로 작업 단위로 나눠 **최대 두 커밋**을 만든다.

1. `issue-{N}.md` 끝에 「자율 루프 결과」 절을 쓴다 (아래 "끝날 때" 모양).
2. 커밋할 파일을 정한다.
   - 스크립트 커밋: 시나리오·Red·Green·화면 연결·Refactor JSON `files`의 합집합 + `Docs/features/{기능}/issue-{N}.md`
   - 에셋 커밋: 화면 연결 JSON `asset_files` (다시 한 바퀴가 있었으면 모든 바퀴의 합집합)
3. `git status --short`와 비교한다.
   - 합집합에 있는 파일과, 그 파일의 `.meta`(새로 만든 `.cs`·에셋·폴더의 `.meta`)만 `git add`한다. `git add -A`나 `git add .`는 쓰지 않는다.
   - 합집합에 없는데 바뀐 파일은 add하지 않고 보고에 적는다.
4. 메시지
   - 스크립트 커밋: `feat: {기능 한국어 이름} 이슈 {N} {이슈 제목}`. 예: `feat: 출석 이슈 2 오늘의 출석 보상 받기`
   - 에셋 커밋: `asset: {기능 한국어 이름} 이슈 {N} {asset_summary}`. 예: `asset: 출석 이슈 2 GameScene 출석 팝업에 받기 버튼 연결`. `asset_files`가 비어 있으면 만들지 않는다.
   - 스크립트 커밋을 먼저 한다 (에셋이 참조하는 스크립트가 앞 커밋에 있도록).
   - 기능 한국어 이름과 이슈 제목은 `issues.md`에서 읽는다.
   - Claude 협력 표시(`Co-Authored-By` 등)는 넣지 않는다 (CLAUDE.md).
5. 커밋 훅(pre-commit 서식, commit-msg 형식)이 실패하면 STOP(커밋 실패)이고 훅을 건너뛰지 않는다.
6. 푸시는 하지 않는다.

## STOP일 때

1. 진행 한 줄을 `[단계] STOP(이유)`로 쓴다.
2. Play 중에 멈췄으면 Play를 멈추게 한다 (Unity Editor가 Play 모드로 남지 않게).
3. `Docs/features/{기능}/issue-{N}.md` 끝에 아래 절을 더한다. 이미 있으면 그 아래에 이어 쓴다.

```markdown
## 자율 루프 STOP

- 때: 2026-12-08
- 단계: Play 확인
- 이유: 3바퀴 해도 실패 1개가 남음 — ClaimButton을 눌러도 GemPill이 0 그대로 (기대 10)
- 끝낸 단계: 시나리오 OK, Red OK, Green OK, 화면 연결 OK
- 커밋: 하지 않음. 바뀐 파일은 작업 트리에 그대로 남아 있다.
```

4. 사람에게 묻지 않고 끝낸다. 범위로 돌리던 중이면 뒤 이슈도 돌리지 않는다.
5. 커밋하지 않으므로 `4.Domain` 변경이 남아 있을 수 있다. Stop 훅(`.claude/hooks/domain-tests.sh`)이 실패한 테스트를 알리는 것은 예상된 일이다. 그 알림을 보고 고치러 들어가지 않는다.

## 끝날 때

이슈마다 `issue-{N}.md` 끝에 「자율 루프 결과」 절을 남기고(커밋에 함께 들어간다), 마지막 보고에도 같은 내용을 쓴다.

```markdown
## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 6 / 경계 5 / 예외 4, 이미 동작 1 |
| Red | OK | 새 테스트 15: 구현 없음 11, 아직 안 함 3, 이미 동작 1 |
| Green | OK | 2번째 시도, 75/75 통과 |
| 화면 연결 | OK | 1바퀴, 스크립트 3 / 에셋 1 |
| Play 확인 | OK | 통과 4, 재현 불가 1 |
| 검증 | OK | EditMode 5/5, Play 4/4 충족 |
| Refactor | OK | 3개 중 3개, 건너뜀 0 |

### 에이전트가 Play로 확인한 것

- [x] Given 1일차가 Ready인 팝업, When ClaimButton을 누르면, Then 젬이 10 늘고 1일차 칸이 Done이 된다.
  - 본 값: GemPill 0 → 10, Slot1 DoneCover·Check 활성, ClaimButton 꺼짐
  - 화면: Recordings/tdd-auto-loop/attendance-issue-2/2.png (git에 올리지 않음)

### 사람이 기기로 볼 것

- [ ] Given 날짜가 바뀌지 않은 채 백그라운드에 갔다 옴, When 앱으로 돌아오면, Then RedDot과 화면이 그대로다.
  - 볼 것: 기기 빌드에서 앱을 백그라운드로 보냈다가 돌아온다 → RedDot과 팝업 칸이 그대로다
  - 왜 사람이: Editor Play로 백그라운드 전환을 재현할 수 없다

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [경계] Attendance.TryClaim — 같은 날 두 번 받으면 false다

### 범위 밖에서 찾은 것 (Refactor)

- UI_AttendancePopup의 _slots null 처리 (새 검사가 필요)

### Play가 남긴 것

- 되돌린 파일: Assets/06_Font/LilitaOne SDF.asset
- 테스트 계정: autoloop-20261208103000@test.com (Editor PlayerPrefs에 남음)
```

- 「에이전트가 Play로 확인한 것」은 검증 JSON의 `play`에서 `"met"`인 것과 Play 확인 JSON의 `observed`·`screenshot`을 옮긴다.
- 「사람이 기기로 볼 것」은 검증 JSON의 `play`에서 `"not_reproducible"`인 것만 옮긴다. 없으면 "없음"이라고 적는다.
- 화면 연결·Play 확인을 건너뛴 이슈(Play 완료 조건 없음)는 두 표 줄에 `건너뜀`을 적는다.

마지막 보고는 이슈마다 위 표와 커밋 해시를 보이고, 범위로 돌렸으면 맨 위에 `이슈 2 OK, 이슈 3 OK, 이슈 4 STOP(Play)`처럼 한 줄로 요약한다. 커밋하지 않은 남은 변경이 있으면 파일 이름을 적는다.

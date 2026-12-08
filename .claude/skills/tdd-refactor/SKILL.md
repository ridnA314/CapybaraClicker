---
name: tdd-refactor
description: Green을 마친 이슈의 코드를 EditMode 테스트가 통과하는 상태를 지키며 구조만 고친다 (TDD의 Refactor 단계). 중복·이름·단일 책임·불필요한 복잡도·규칙 위반을 점검해 목록을 승인받은 뒤 하나씩 고친다. 예 - "/tdd-refactor 1", "/tdd-refactor attendance 2", "이슈 1 리팩터링".
argument-hint: "[기능] <이슈 번호>"
---

# tdd-refactor

Green으로 테스트를 통과시킨 코드의 **구조만** 고친다. 동작은 바꾸지 않는다. 고칠 때마다 EditMode 테스트 전체를 돌려 통과하는 상태를 지킨다.

**입력**: `$ARGUMENTS`

## 제약

- **새 기능을 넣지 않는다.** 새 public 멤버, 새 분기, 새 검사, 새 예외를 더하지 않는다. 동작이 바뀌는 수정은 리팩터링이 아니다.
- **테스트 파일을 고치지 않는다.** `Assets/01_Script/Tests/` 아래 파일은 읽기만 한다.
- **이번 이슈에서 바뀐 파일 밖은 고치지 않는다.** 밖에서 문제를 찾으면 보고에만 적는다.
- **씬, 프리팹, 에셋은 고치지 않는다.** `.unity`, `.prefab`, `.asset`, `.meta`는 건드리지 않는다. 직렬화 필드 이름(`[SerializeField]`)을 바꾸면 씬·프리팹의 연결이 끊기므로 바꾸지 않는다. 꼭 필요하면 `[FormerlySerializedAs]` 없이 바꾸지 말고 목록에 "씬 연결 영향"으로 적어 사람이 정하게 한다.
- **시그니처를 바꾸지 않는다.** `issue-{N}.md` 1절에 승인된 public 이름·매개변수·반환 타입·실패하는 경우는 그대로 둔다. 바꿔야 한다고 판단되면 목록에 "시그니처 변경 제안"으로만 적는다.
- **문서는 고치지 않는다.** `issues.md`, `issue-{N}.md`, `prd.md`, `spec.md`는 그대로 둔다.
- 승인을 받기 전에는 코드를 고치지 않는다.

## 0. 입력 해석

- `$ARGUMENTS`가 숫자 하나(`1`)이면 이슈 번호다. 기능은 `Docs/features/*/issue-{N}.md`를 찾아 정한다.
  - 하나뿐이면 그 기능을 쓴다.
  - 여러 개이면 멈추고 기능 이름을 묻는다 (예: `/tdd-refactor attendance 1`).
- `$ARGUMENTS`가 두 개(`attendance 1`)이면 앞은 기능 폴더 이름, 뒤는 이슈 번호다.
- `issue-{N}.md` 2절에 `[ ]` 시나리오가 남아 있으면 Green이 끝나지 않은 것이다. 멈추고 `/tdd-green {N}`을 먼저 하라고 알린다.

## 1. 규칙 읽기

- `CLAUDE.md`: 이름 규칙, 중괄호·들여쓰기, Unity 규칙(`[SerializeField] private`, Unity 메서드의 `private`, 한국어 주석, 호출 깊이 1~2단계, `SingletonBehaviour<T>`, Manager는 UI를 모름, `EffectFactory`)
- `.claude/rules/`의 규칙 파일 모두
  - 아웃게임(`OutGame`, `UI`)이면 `outgame.md`: 다섯 계층, 참조 방향, 화면의 이벤트 구독·해제, `ToFormattedString()`
  - 인게임(`InGame`)이면 `ingame.md`
- `Docs/features/{기능}/issue-{N}.md` 1절 시그니처: 바꾸면 안 되는 것의 목록이다.

## 2. 시작 상태 확인

EditMode 테스트 전체를 돌린다 (아래 "테스트 돌리는 법").

- 모두 통과하면 그 목록을 **기준 목록**으로 적어 둔다.
- 하나라도 실패하면 **리팩터링을 시작하지 않는다.** 실패한 테스트와 메시지를 알리고 끝낸다. 실패를 고치는 일은 Green 단계다.
- Editor에 연결할 수 없으면 시작하지 않는다. 테스트로 지킬 수 없는 리팩터링은 하지 않는다.

## 3. 이번 이슈에서 바뀐 파일 찾기

커밋 전이면 `git status`와 `git diff`로, 이미 커밋했으면 이슈의 커밋에서 찾는다. 둘을 합친다.

- **커밋하지 않은 것**: `git status --short`, `git diff --name-only`, 새 파일(`??`)
- **이미 커밋한 것**: `git log --oneline --grep "이슈 {N}"`로 이 이슈의 커밋을 찾고, `git show --name-only --pretty=format: <커밋>`으로 파일을 모은다. 커밋 메시지에 이슈 번호가 없으면 `issue-{N}.md` 1절 "파일 자리" 표의 파일을 쓴다.
- **뺄 것**
  - 테스트 파일: `Assets/01_Script/Tests/**`
  - 씬·프리팹·에셋·메타: `*.unity`, `*.prefab`, `*.asset`, `*.meta`
  - 문서: `*.md`
  - 이번 이슈와 상관없이 원래 바뀌어 있던 파일 (예: Play 중에 바뀐 글꼴 에셋)
- 남은 `.cs` 파일이 점검 대상이다. 목록을 보여 줄 때 함께 적는다.

## 4. 다섯 가지로 점검하기

대상 파일을 모두 읽고 아래를 본다. 찾은 것마다 `파일:줄`, 무엇이 문제인지, 어떻게 고칠지를 적는다.

1. **중복**: 같은 로직이나 같은 검사가 두 곳 이상에서 되풀이되는가
   - 예: 생성자와 정적 검사 함수가 같은 `null` 검사를 따로 한다
   - 다른 파일에서도 쓰이는 중복만 새 메서드로 뺀다. 한 파일 안의 두 줄짜리 중복은 그대로 두는 편이 나을 수 있다. 판단을 적는다.
2. **이름**: 이름이 의도를 드러내는가
   - 지역 변수, `private` 필드, `private` 메서드만 바꾼다. public 이름은 시그니처라 바꾸지 않는다.
   - `[SerializeField]` 필드 이름은 바꾸지 않는다 (제약 참고).
   - CLAUDE.md 용어 표와 `prd.md` 용어 정의의 코드 이름을 따른다.
3. **단일 책임**: 클래스나 메서드 하나가 너무 많은 일을 하는가
   - 메서드 하나에 단계 주석이 많고 서로 다른 일을 한다면 나눌 후보다.
   - 단, CLAUDE.md의 "다른 곳에서 다시 쓰지 않는 코드는 호출 깊이 1~2단계까지만 분리" 규칙을 지킨다. 나누는 것이 더 읽기 어렵다면 나누지 않는다.
4. **불필요한 복잡도**
   - 매직 넘버: 뜻이 있는 숫자는 `const`나 이미 있는 상수(예: `Attendance.SlotCount`)로 바꾼다. 기획 값이면 코드가 아니라 ScriptableObject에서 읽어야 하므로, 고치지 말고 "기획 값이 코드에 있음"으로 적는다.
   - 깊은 중첩: 일찍 반환(guard clause)으로 줄일 수 있는가
   - 쓰지 않는 추상화: 구현이 하나뿐이고 테스트도 쓰지 않는 인터페이스, 쓰지 않는 `using`, 쓰지 않는 `private` 멤버, 쓰지 않는 매개변수
5. **규칙 위반**: CLAUDE.md와 규칙 파일에 어긋나는 코드
   - 이름·서식(PascalCase, `_camelCase`, 중괄호 새 줄, 공백 4칸)
   - `[SerializeField] private` 대신 public 필드, Unity 메서드에 `private` 빠짐
   - 클래스 위 한 줄 주석, 메서드 안 단계마다 한 줄 주석이 빠짐
   - 싱글톤을 직접 구현함, `Awake` override에서 `base.Awake()`를 맨 앞에서 부르지 않음
   - Manager가 UI·uGUI·TMP를 참조함, Manager끼리 서로 부름
   - 참조 방향 위반 (아래 계층이 위 계층을 앎)
   - 화면이 `Start`에서 구독하고 `OnDestroy`에서 `null`을 보고 해제하지 않음, `Update`에서 값을 읽음
   - 큰 숫자를 `ToFormattedString()` 없이 적음

**고치지 않는 것도 적는다.** 문제처럼 보이지만 일부러 그렇게 둔 것(시그니처, 승인된 결정, 다음 이슈에서 채울 자리)은 "그대로 둠"과 이유를 적는다.

## 5. 고칠 목록 승인 ⏸

아래를 보여 준다.

- 점검 대상 파일 목록
- 고칠 목록 표: `번호 | 분류(중복/이름/단일 책임/복잡도/규칙) | 파일:줄 | 지금 | 고친 뒤`
- 그대로 두는 것과 이유
- 범위 밖에서 찾은 문제 (이번 이슈 밖의 파일, 씬·프리팹, 시그니처 변경 제안, 기획 값이 코드에 있음)

찾은 것이 없으면 "고칠 것 없음"이라고 알리고 끝낸다.

**승인을 받을 때까지 멈춘다.** 사람이 번호를 골라 일부만 승인하면 그것만 고친다.

## 6. 하나씩 고치고 테스트 돌리기

승인된 목록을 번호 순서대로 하나씩 고친다.

1. 한 항목만 고친다. 여러 항목을 한 번에 고치지 않는다. 테스트가 깨졌을 때 무엇 때문인지 알 수 있어야 한다.
2. 서식 검사: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`
3. 컴파일하고 EditMode 테스트 전체를 돌린다.
4. 판정
   - **기준 목록이 모두 통과**: 다음 항목으로 간다.
   - **테스트가 깨짐 또는 컴파일 오류**: 7로 간다.

## 7. 깨지면 바로 되돌리기

- 방금 한 Edit의 반대 Edit로 **바로 되돌린다.** `git checkout`이나 `git stash`로 파일 전체를 되돌리지 않는다. 앞에서 끝낸 리팩터링까지 사라지기 때문이다.
- 되돌린 뒤 테스트를 다시 돌려 기준 목록이 모두 통과하는지 확인한다.
- 다른 방법으로 다시 시도한다. 한 항목에 **최대 3번**까지 시도한다.
- 3번 모두 깨지면 그 항목은 건너뛴다. 무엇을 시도했고 어떤 테스트가 왜 깨졌는지 보고에 적는다.
- 깨진 테스트를 통과시키려고 테스트를 고치지 않는다. 테스트가 깨졌다는 것은 동작이 바뀌었다는 뜻이다.

## 8. 결과 보고

첫 줄은 이 형식으로 쓴다.

> **리팩터링 N개 중 N개 완료** (EditMode 전체 T개 통과)

그 아래에 적는 것
- 항목마다 고치기 전과 후를 짧게 적는다. 필요하면 짧은 코드 조각을 보인다.
- 건너뛴 항목과 이유, 되돌린 시도
- 그대로 둔 것과 범위 밖에서 찾은 문제
- 서식 검사, 컴파일, 테스트 결과
- 바뀐 파일 목록. 커밋은 사람이 요청할 때 `refactor` 타입으로 한다.

## 테스트 돌리는 법

`/tdd-green`과 같은 방법이다.

1. **컴파일**
   - `unity recompile --json --no-banner --non-interactive`를 실행한다.
   - `400 Bad Request`가 오면 Unity Editor MCP의 recompile 도구를 쓰고, recompile_status가 `completed`나 `up_to_date`가 될 때까지 기다린다. `compilationFailed`가 `true`이면 테스트를 돌리지 않고 고친다.
2. **실행**: `unity command test run --mode editor --result-only --no-banner --non-interactive`
3. **결과 읽기**
   - 테스트가 하나라도 실패하면 CLI는 `400 Bad Request`와 실패한 이름 일부만 돌려준다. 명령 오류가 아니다.
   - 테스트별 결과는 `%USERPROFILE%\AppData\LocalLow\{companyName}\{productName}\TestResults.xml`에서 읽는다. 회사·제품 이름은 `ProjectSettings/ProjectSettings.asset`의 `companyName`, `productName`이다.
   - 결과 파일의 수정 시각이 방금 실행한 시각인지 먼저 확인한다. 아니면 다시 돌린다.
   - `<test-run … total= passed= failed=>`에서 수를, `<test-case … methodname= result=>`와 그 안의 `<message>`에서 테스트별 결과를 읽는다.
4. Editor에 연결할 수 없으면 고치는 것을 멈추고 "테스트 미확인"으로 알린다. **테스트를 돌리지 못한 채로 다음 항목으로 넘어가지 않는다.**

---
name: test-scenarios
description: 이슈 하나를 구현하기 전에 시그니처를 정하고, 그 이슈의 완료 조건에서 테스트 시나리오(정상/경계/예외)를 뽑아 Docs/features/{기능}/issue-{N}.md에 적는다. 예 - "/test-scenarios 1", "/test-scenarios attendance 2", "이슈 1 테스트 시나리오 뽑아줘".
argument-hint: "[기능] <이슈 번호>"
---

# test-scenarios

이슈 하나를 구현하기 전에 두 가지를 정한다.
- **시그니처**: 이슈에서 만들 클래스·메서드·프로퍼티의 모양
- **테스트 시나리오**: 그 시그니처를 무엇으로 검사할지

다음 단계에서 이 시나리오를 실패하는 테스트로 바꾼다. 이 Skill은 그 앞에서 멈춘다.

**입력**: `$ARGUMENTS`

## 하지 않는 것

- **구현 코드와 테스트 코드는 쓰지 않는다.** `.cs` 파일을 만들거나 고치지 않는다.
- `issues.md`, `prd.md`, `spec.md`는 고치지 않는다. 시그니처를 정하다가 이 문서들과 어긋나는 곳을 찾으면, 멈추고 사람에게 알린다.
- 승인을 받기 전에는 다음 순서로 넘어가지 않는다. 승인은 두 번 받는다 (순서 2, 7).

## 0. 입력 해석

- `$ARGUMENTS`가 숫자 하나(`1`)이면 이슈 번호다. 기능은 `Docs/features/*/issues.md`를 찾아 정한다.
  - `issues.md`가 하나뿐이면 그 기능을 쓴다.
  - 여러 개이면 멈추고 기능 이름을 묻는다 (예: `/test-scenarios attendance 1`).
- `$ARGUMENTS`가 두 개(`attendance 1`)이면 앞은 기능 폴더 이름, 뒤는 이슈 번호다.
- 이슈 번호가 `issues.md`에 없으면 있는 이슈 목록을 보여 주고 멈춘다.
- git에 올라간 폴더 이름은 `Docs`(대문자)다. 문서에는 `Docs/features/{기능}/`로 적는다.
- `issue-{N}.md`가 이미 있으면 먼저 읽는다.
  - 승인된 시그니처만 있으면 순서 4부터 이어 간다.
  - 둘 다 승인되어 있으면 그 사실을 알리고, 다시 만들지 물어본다.

## 1. 읽고 시그니처 정하기

**읽을 것**
- `Docs/features/{기능}/issues.md`의 이슈 N: 설명, 만드는 것, 완료 조건
- `Docs/features/{기능}/prd.md`: ADR(특히 ADR-001 구조 결정)과 용어 정의
- `Docs/features/{기능}/spec.md`: 규칙, 저장, Edge Case
- 앞 이슈의 `issue-{M}.md`: 승인된 시그니처. 앞 이슈가 아직 구현되지 않았으면 이 시그니처를 이미 있는 것으로 보고 쓴다.
- `CLAUDE.md`와 규칙 파일: 아웃게임이면 `.claude/rules/outgame.md`, 인게임이면 `.claude/rules/ingame.md`
- 지금 코드
  - 따라 할 패턴: `Assets/01_Script/OutGame/Upgrade/4.Domain/`의 `Upgrade`(엔티티), `IReadOnlyUpgrade`(읽기 전용 약속), `UpgradeSpec`·`UpgradeSpecTableSO`(기획 값 표), `IUpgradeRepository`(저장소 약속)
  - 함께 볼 것: `UpgradeManager`(Manager 모양), `PurchaseUpgradeUseCase`(`CanExecute`/`Execute`), `Currency`(값 객체)
  - 기존 테스트: `Assets/01_Script/Tests/Editor/`

**정할 것**
- 이슈의 "만드는 것"에 나온 타입 모두. 타입마다 아래를 정한다.
  - 이름, 종류(class / sealed class / readonly struct / interface / enum / ScriptableObject / MonoBehaviour), 파일 자리
  - public 메서드: 매개변수, 반환 타입
  - public 프로퍼티: 타입, 읽기만 하는지
  - 상수, 이벤트(`event Action<…>`)
  - MonoBehaviour와 ScriptableObject는 `[SerializeField] private` 칸
- 이미 있는 타입을 바꾸면 무엇이 더해지고 무엇이 바뀌는지만 적는다.
- **실패하는 경우**: 메서드마다 어떤 입력·상태에서 무엇을 돌려주는지(`false`, 0, 빈 목록, 기본값)나 어떤 예외(`ArgumentNullException`, `ArgumentOutOfRangeException`, `InvalidOperationException` 등)를 던지는지 적는다.

**시그니처 규칙**
- CLAUDE.md 이름 규칙을 따른다. 클래스·메서드·프로퍼티·이벤트·상수는 PascalCase, 매개변수는 camelCase, 인터페이스는 `I` + PascalCase로 쓴다. 용어 표와 `prd.md` 용어 정의의 코드 이름을 그대로 쓴다.
- 패턴을 따른다.
  - **엔티티**: 상태는 `private set`으로 막고, 바깥에는 `IReadOnly…`로 읽기만 내어 준다. 생성자에서 말이 안 되는 값은 예외로 막는다. 상태를 바꾸는 방법은 `Try…(): bool`이다.
  - **기획 값**: 한 줄은 `[Serializable]` 클래스(`…Spec`), 표는 `…TableSO`로 둔다. SO는 `IReadOnlyList<…>`로만 내어 준다.
  - **저장소 약속**: Domain에 둔다. Load는 값이 없거나 깨졌을 때 예외 대신 기본값을 돌려준다고 주석에 적는다.
  - **UseCase**: `CanExecute(…)`와 `Execute(…)`를 둔다. 상태는 들지 않는다.
  - **Manager**: `SingletonBehaviour<T>`를 상속하고, 상태를 바꾼 뒤 이벤트를 한 번 낸다.
- **EditMode 테스트에서 만들 수 있어야 한다.**
  - 시간, 저장, Unity 객체를 Domain이 직접 읽지 않는다. 날짜 같은 것은 인자로 받는다.
  - SO의 `private` 칸은 테스트에서 채우기 어렵다. 그래서 검사 규칙은 SO가 아니라 목록이나 값을 받는 Domain 함수로 둔다. 한 줄 클래스(`…Spec`)는 `new`로 만들 수 있는 기본값을 둔다.
- 구현 코드는 쓰지 않는다. 시그니처는 몸통 없는 선언으로 적고, 선언 위에 한 줄 한국어 주석으로 무엇을 하는지 적는다.

## 2. 시그니처 승인 ⏸

정한 시그니처를 대화에 보여 준다.
- 파일 자리 표
- 타입별 선언 코드 블록
- 실패하는 경우 표
- 앞 이슈나 문서와 다르게 정한 곳, 또는 가정한 곳

**승인을 받을 때까지 멈춘다.** 고쳐 달라는 답이 오면 고쳐서 다시 보여 준다.

## 3. 시그니처를 `issue-{N}.md` 위쪽에 적기

승인된 시그니처를 `Docs/features/{기능}/issue-{N}.md`의 "1. 시그니처" 절에 적는다. 파일 모양은 맨 아래 "issue-{N}.md 모양"을 따른다.

## 4. 테스트 시나리오 뽑기

승인된 시그니처의 public 동작마다 시나리오를 뽑는다. EditMode 테스트로 확인할 수 있는 대상만 다룬다: Domain 타입과 순수 C# 함수. MonoBehaviour와 PlayerPrefs는 다루지 않는다.

**세 갈래로 나눈다**
- **정상**: 규칙대로 쓰면 기대하는 결과가 나온다
- **경계**: 0, 1, 최대값, 개수 경계(예: 7칸의 7번째와 8번째), 날짜 경계(같은 날·다음 날·하루 전), 반복이 돌아가는 지점, 시각만 다른 같은 날
- **예외**: `null`, 음수, 정의되지 않은 enum 값, 개수가 틀린 표, 상태상 할 수 없는 호출. 결과가 예외인지, `false`·기본값을 돌려주는지 적는다

**형식**

```markdown
- [ ] [정상] 대상 — 조건이면 기대 동작이다
- [ ] [경계] 대상 — 조건이면 기대 동작이다
- [ ] [예외] 대상 — 조건이면 기대 동작이다
```

- **대상**은 `타입.멤버` 형식이다 (예: `Attendance.TryClaim`, `AttendanceRewardTable.Validate`).
- **조건**은 준비한 상태와 입력이다. **기대 동작**은 확인할 수 있는 값이나 예외 타입이다.
- 시나리오 하나에는 확인하는 것 하나만 둔다.
- 테스트 코드는 쓰지 않는다.

## 5. 시나리오를 `issue-{N}.md` 아래쪽에 적기

"2. 테스트 시나리오" 절에 정상 / 경계 / 예외 순서로 적는다.

## 6. 완료 조건과 대조하기

`issues.md` 이슈 N의 완료 조건을 하나씩 본다.

- **EditMode 테스트 완료 조건**
  - 각 조건에 맞는 시나리오가 있는지 본다.
  - 없으면 시나리오를 더한다.
  - 결과를 "완료 조건 대조" 표로 적는다: `EditMode 완료 조건 | 시나리오`
- **「Play로 확인」 완료 조건**
  - 시나리오로 만들지 않는다.
  - `issue-{N}.md`의 "3. Play로 확인" 절에 체크박스로 그대로 옮겨 적는다.
- **시나리오는 있는데 완료 조건이 없는 것**: 완료 조건에 더하자고 제안만 한다. `issues.md`는 고치지 않는다.
- 앞 이슈의 테스트가 계속 통과해야 한다는 완료 조건("앞 이슈의 테스트가 모두 통과한다")은 대조 표에 "회귀: 기존 테스트 전체"로 적는다.

## 7. 시나리오 승인 ⏸

아래를 보여 준다.
- 정상 / 경계 / 예외 시나리오 수
- 시나리오 목록
- 완료 조건 대조 표
- 대조하며 더한 시나리오
- 완료 조건에 더하자고 제안하는 것

**승인을 받을 때까지 멈춘다.** 고쳐 달라는 답이 오면 `issue-{N}.md`를 고치고 다시 보여 준다. 승인되면 두 절의 제목 옆에 `(승인됨)`을 붙이고 끝낸다. 실패하는 테스트로 바꾸는 일은 다음 단계에서 사람이 요청한다.

## issue-{N}.md 모양

````markdown
# 이슈 N. {issues.md의 이슈 제목}

- 기준: [issues.md](issues.md) 이슈 N, [prd.md](prd.md), [spec.md](spec.md)

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `Attendance` | class (엔티티) | `Assets/01_Script/OutGame/Attendance/4.Domain/Attendance.cs` |

### 선언

```csharp
// 하는 일 한 줄.
public class Attendance : IReadOnlyAttendance
{
    // 하는 일 한 줄.
    public const int SlotCount = 7;

    // 하는 일 한 줄.
    public int ClaimedCount { get; private set; }

    // 하는 일 한 줄.
    public bool TryClaim(DateTime today);
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance` 생성자 | `claimedCount < 0` | `ArgumentOutOfRangeException` |
| `Attendance.TryClaim` | 오늘 이미 받음 | `false`를 돌려주고 상태를 바꾸지 않음 |

## 2. 테스트 시나리오 (승인됨)

테스트 파일: `Assets/01_Script/Tests/Editor/{도메인}/{대상}Tests.cs`

### 정상
- [ ] [정상] 대상 — 조건이면 기대 동작이다

### 경계
- [ ] [경계] 대상 — 조건이면 기대 동작이다

### 예외
- [ ] [예외] 대상 — 조건이면 기대 동작이다

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given …, When …, Then … | [정상] … |

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play나 기기 빌드로 확인한다.

- [ ] Given …, When …, Then ….
````

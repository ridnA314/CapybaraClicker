---
name: tdd-red
description: issue-{N}.md에서 승인된 시그니처와 테스트 시나리오를 읽어, 컴파일만 되는 빈 껍데기(stub)와 실패하는 NUnit EditMode 테스트로 바꾼다 (TDD의 Red 단계). 예 - "/tdd-red 1", "/tdd-red attendance 2", "이슈 1 시나리오를 실패하는 테스트로".
argument-hint: "[기능] <이슈 번호>"
---

# tdd-red

`/test-scenarios`로 승인된 시나리오를 **실패하는 테스트**로 바꾼다. 테스트가 컴파일되도록 시그니처대로 빈 껍데기(stub)도 만든다. 구현은 다음 단계에서 한다.

**입력**: `$ARGUMENTS`

## 제약

- **테스트 파일과 stub만 만든다.** stub에 구현을 넣지 않는다.
- 씬, 프리팹, 에셋(ScriptableObject `.asset` 포함)은 만들지 않는다.
- `issue-{N}.md`, `issues.md`, `prd.md`, `spec.md`는 고치지 않는다.
- 기존 테스트와 이미 구현된 코드는 고치지 않는다.

### 이 단계에서 테스트가 실패하는 것은 정상이다

CLAUDE.md에는 "4.Domain을 고친 뒤에는 EditMode 테스트가 모두 통과해야 끝난 것"이라는 규칙이 있다. 또 Stop 훅 `.claude/hooks/domain-tests.sh`는 4.Domain 변경이 있을 때 실패한 테스트를 알리며 멈춘다.

**Red 단계에서는 새 테스트가 `NotImplementedException`으로 실패하는 것이 목표다.**
- 훅이 새 테스트의 실패를 알려도 stub에 구현을 넣어 통과시키지 않는다. 결과 보고에 "Red 단계라 의도한 실패"라고 적는다.
- 단, 훅이 알린 실패 가운데 **기존 테스트**의 실패나 **컴파일 오류**가 있으면 그것은 고쳐야 할 문제다.

## 0. 입력 해석

- `$ARGUMENTS`가 숫자 하나(`1`)이면 이슈 번호다. 기능은 `Docs/features/*/issue-{N}.md`를 찾아 정한다.
  - 하나뿐이면 그 기능을 쓴다.
  - 여러 개이면 멈추고 기능 이름을 묻는다 (예: `/tdd-red attendance 1`).
- `$ARGUMENTS`가 두 개(`attendance 1`)이면 앞은 기능 폴더 이름, 뒤는 이슈 번호다.
- git에 올라간 폴더 이름은 `Docs`(대문자)다.

## 1. issue-{N}.md 읽기

`Docs/features/{기능}/issue-{N}.md`에서 아래를 읽는다.
- **1. 시그니처**: 파일 자리, 선언, 실패하는 경우
- **2. 테스트 시나리오**: 테스트 파일 자리, 정상 / 경계 / 예외 시나리오, 완료 조건 대조

**멈추는 경우**
- `issue-{N}.md`가 없으면 멈추고 `/test-scenarios {N}`을 먼저 하라고 알린다.
- 두 절 중 하나라도 제목에 `(승인됨)`이 없으면 멈추고, 승인이 먼저라고 알린다.
- 시나리오에 필요한 타입이나 멤버가 시그니처에 없으면 멈추고 알린다. 시그니처를 직접 바꾸지 않는다.

함께 읽는 것
- `CLAUDE.md`의 코드 규칙
- 기존 테스트 `Assets/01_Script/Tests/Editor/**/*Tests.cs`: 이름과 주석 모양을 맞춘다

## 2. stub 만들기

목적은 **테스트가 컴파일되게 하는 것**뿐이다.

**만드는 범위**
- 시그니처의 **4.Domain 타입은 모두** 만든다.
- 그 밖의 계층(Manager, UseCase, Repository, UI)은 **테스트가 참조할 때만** 만든다. 만들지 않은 타입은 보고에 적는다. 구현 단계에서 시그니처대로 만든다.
- 시그니처의 "파일 자리"에 만든다. 폴더가 없으면 만든다. `.meta`는 Unity가 다시 컴파일하면서 만든다.
- 이미 있는 타입이면(앞 이슈에서 만든 타입) **새로 더해진 멤버만** stub으로 더한다. 이미 있는 멤버는 건드리지 않는다.

**stub 모양**

| 시그니처 항목 | stub |
| --- | --- |
| 메서드·생성자 | 본문에 `throw new NotImplementedException();` 한 줄만 둔다 |
| 값을 돌려주는 프로퍼티 | `=> throw new NotImplementedException();` |
| `private set`이 있는 프로퍼티 | `{ get => throw new NotImplementedException(); private set => throw new NotImplementedException(); }` |
| `const` 값, enum 멤버 | 시그니처에 적힌 값 그대로. 값이 곧 시그니처다 |
| `[SerializeField] private` 칸 | 시그니처에 적힌 타입과 기본값 그대로 |
| `event` | 시그니처대로 선언만 한다 |
| 클래스 상속, 인터페이스 구현, 특성(`[Serializable]`, `[CreateAssetMenu]`) | 시그니처대로 쓴다 |

- 클래스 위 한 줄 주석과 멤버 위 한 줄 주석은 시그니처에 적힌 주석을 그대로 쓴다.
- 메서드 본문에 단계 주석은 달지 않는다. 구현 단계에서 단다.
- 필요한 `using`(`System`, `System.Collections.Generic`, `UnityEngine` 등)만 넣는다.
- CLAUDE.md 서식을 지킨다: 공백 4칸, 중괄호는 새 줄, Unity 메서드에도 `private`/`protected override`를 적는다.

## 3. 시나리오를 NUnit 테스트로 바꾸기

시나리오 하나가 테스트 메서드 하나다. 시나리오를 빠뜨리거나 합치지 않는다.

**자리**
- `issue-{N}.md` 2절에 적힌 테스트 파일에 둔다 (`Assets/01_Script/Tests/Editor/{도메인}/{대상}Tests.cs`).
- 파일 하나에 테스트 클래스 하나를 둔다. 클래스 이름은 파일 이름과 같다.
- 파일이 이미 있으면 기존 테스트는 그대로 두고 새 테스트만 더한다.

**클래스**
- `using NUnit.Framework;`와 필요한 `using`을 넣는다.
- 클래스 위에 무엇을 확인하는 테스트인지 한 줄 주석을 단다. 공통으로 쓰는 준비 값(예: "올바른 표")이 있으면 한 줄 더 적는다.
- 여러 테스트가 같은 준비 값을 쓰면 `private static` 도우미 메서드로 만든다 (예: `CreateValidRewards()`). 도우미 안에도 단계 주석을 단다.

**메서드 이름**
- 시나리오의 「조건이면 기대 동작이다」 부분을 밑줄(`_`)로 이은 한국어 이름이다. 기존 테스트 이름(`레벨_0이면_비용은_기본_비용이다`)과 같은 모양이다.
- 식별자에 쓸 수 없는 글자는 이렇게 다룬다.
  - 따옴표, 괄호, 쉼표, 마침표, 백틱, `—`는 뺀다.
  - `-1`은 `마이너스_1`로 쓴다.
  - `null`은 그대로 쓴다.
  - 타입 이름(`ArgumentNullException`)은 그대로 쓴다.
- 이름은 숫자로 시작하지 않는다.
- 같은 클래스 안에서 이름이 겹치면 앞에 대상을 붙여 구별한다 (예: `생성자는_칸이_6개이면_ArgumentException을_던진다`).
- 메서드에 `[Test]`를 붙이고, 반환형은 `void`, 접근자는 `public`이다.

**본문**: 기존 테스트처럼 세 단계 주석을 단다.

```csharp
[Test]
public void 칸이_6개이면_칸_수_항목_하나를_돌려준다()
{
    // 준비: 칸이 6개인 보상 표를 만든다.
    List<AttendanceRewardSpec> rewards = CreateValidRewards();
    rewards.RemoveAt(6);

    // 실행: 표를 검사한다.
    IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

    // 확인: 칸 수 항목 하나만 있어야 한다.
    Assert.That(errors, Has.Count.EqualTo(1));
}
```

- 예외를 기대하는 시나리오는 실행과 확인이 한 문장이다. 이때 주석은 `// 실행·확인: …`로 하나만 단다. 쓰는 형식은 `Assert.Throws<기대 예외>(() => …)`이다.
- 확인은 시나리오의 기대 동작 **하나만** 본다. 실수 비교는 `.Within(1e-9)`를 쓴다.
- 항목 목록의 내용을 볼 때는 문구 전체를 비교하지 않는다. 개수와 핵심 낱말(예: "3일차", "수량")이 들어 있는지만 본다.
- 날짜가 필요하면 `new DateTime(2026, 1, 1)`처럼 고정된 날짜를 쓴다. `DateTime.Now`는 쓰지 않는다.
- PlayerPrefs, 씬, MonoBehaviour 생명주기에 기대는 테스트는 만들지 않는다. 그런 시나리오가 있으면 멈추고 알린다.

## 4. 컴파일하고 EditMode 테스트 돌리기

1. **서식**: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`. 어긋나면 고친다.
2. **컴파일**: `unity recompile --json --no-banner --non-interactive`. Unity CLI가 없으면 Unity Editor MCP의 recompile 도구를 쓴다.
3. **테스트**: `unity command test run --mode editor --result-only --no-banner --non-interactive`로 **EditMode 테스트 전체**를 돌린다. MCP를 쓸 때도 전체를 돌린다.
4. Editor에 연결할 수 없으면 컴파일과 테스트를 하지 않는다. 결과 보고에 "컴파일·테스트 미확인"이라고 적고 끝낸다.

**결과를 이렇게 다룬다**

| 결과 | 할 일 |
| --- | --- |
| 컴파일 오류 | 테스트나 stub의 오타·`using`·타입을 고치고 다시 돌린다. 시그니처와 다르게 고치지 않는다 |
| 새 테스트가 `NotImplementedException`으로 실패 | **목표대로다.** 그대로 둔다 |
| 새 테스트가 다른 이유로 실패 (단언 실패, `NullReferenceException`, 다른 예외) | 테스트를 고친다. 준비가 잘못됐거나, stub에 닿기 전에 테스트 코드가 깨진 경우다. 고친 뒤에는 `NotImplementedException`으로 실패해야 한다 |
| 새 테스트가 처음부터 통과 | 고치지 않고 **왜 통과하는지** 보고에 적는다 (예: `const` 값이나 enum처럼 시그니처 자체가 값이라서) |
| 기존 테스트가 실패 | stub이나 새 테스트가 기존 코드와 부딪친 것이다. 원인을 찾아 고친다. 기존 테스트와 기존 구현은 고치지 않는다. 고칠 수 없으면 멈추고 알린다 |

- 예외를 기대하는 테스트(`Assert.Throws<ArgumentException>`)도 stub이 `NotImplementedException`을 던지면 실패한다. 메시지에 "NotImplementedException"이 보이면 목표대로다.
- 고치고 다시 돌리기를 반복해도 새 테스트가 `NotImplementedException` 말고 다른 이유로 실패하면, 멈추고 어떤 테스트가 왜 그런지 알린다.

## 5. 결과 보고

첫 줄은 이 형식으로 쓴다.

> **새 테스트 N개 중 N개 실패, 기존 테스트 N개 통과**

그 아래에 적는 것
- 실패 이유별 수 (예: `NotImplementedException` 24개). 다른 이유가 있으면 테스트 이름과 이유
- 처음부터 통과한 새 테스트와 그 이유
- 만든 파일: stub 파일과 테스트 파일. 기존 파일에 더한 경우도 따로 적는다
- 만들지 않은 시그니처 타입 (Manager·UI 등)과, 구현 단계에서 만들 것이라는 메모
- 서식 검사, 컴파일 결과. 확인하지 못했으면 "미확인"
- Stop 훅이 새 테스트 실패를 알렸다면 "Red 단계라 의도한 실패"
- 다음 단계: 이 테스트를 통과시키는 구현 (Green)

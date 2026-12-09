# 이슈 5. 잘못된 기획 값과 빠진 Manager 막기

- 기준: [issues.md](issues.md) 이슈 5, [prd.md](prd.md) ADR-008, [spec.md](spec.md)

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `FeverRule` (고침) | readonly struct. `Validate`를 더하고 생성자가 검사한다 | `Assets/01_Script/InGame/Fever/4.Domain/FeverRule.cs` |
| `FeverManager` (고침) | MonoBehaviour. `Awake`에서 `_table` null 검사 (EditMode 대상 아님) | `Assets/01_Script/InGame/Fever/3.Manager/FeverManager.cs` |
| `Capybara` (고침) | `Hit`에서 `FeverManager.Instance` null이면 배율 1, `AddClick()` 안 부름 (EditMode 대상 아님) | `Assets/01_Script/InGame/Capybara/Capybara.cs` |
| `UI_FeverGauge` (고침) | `Start`에서 `FeverManager.Instance` null이면 그리지도 구독하지도 않음 (EditMode 대상 아님) | `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` |

### 선언

```csharp
public readonly struct FeverRule
{
    // 세 값 중 0 이하인 항목을 모두 이어 붙인 ArgumentException 하나를 던진다. 통과하면 값을 그대로 든다.
    public FeverRule(int clicksToFever, float duration, double damageMultiplier);

    // 0 이하인 항목(ClicksToFever, Duration, DamageMultiplier)마다 메시지 하나씩 담아 돌려준다. 문제가 없으면 빈 목록이다.
    public static IReadOnlyList<string> Validate(int clicksToFever, float duration, double damageMultiplier);
}

public class FeverManager : SingletonBehaviour<FeverManager>
{
    // base.Awake() 뒤에 _table이 null이면 InvalidOperationException을 던진다.
    protected override void Awake();
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `FeverRule.Validate` | `clicksToFever <= 0` | 목록에 `ClicksToFever` 항목이 들어감 |
| `FeverRule.Validate` | `duration <= 0` | 목록에 `Duration` 항목이 들어감 |
| `FeverRule.Validate` | `damageMultiplier <= 0` | 목록에 `DamageMultiplier` 항목이 들어감 |
| `FeverRule.Validate` | 0 초과 1 미만의 배율 | 막지 않음 (빈 목록) |
| `FeverRule` 생성자 | `Validate`가 빈 목록이 아님 | 모든 항목을 이어 붙인 `ArgumentException` 하나 |
| `FeverManager.Awake` | `_table == null` | `InvalidOperationException` |

가정: 이슈 1~4의 승인된 시그니처는 바꾸지 않는다. 메시지는 항목 이름(`ClicksToFever`, `Duration`, `DamageMultiplier`)을 포함한다. NaN은 다루지 않는다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverRuleTests.cs`

### 정상
- [x] [정상] `FeverRule.Validate` — 값 (30, 8, 2)이면 빈 목록이다
- [x] [정상] `FeverRule.ClicksToFever` — 값 (30, 8, 2)로 만들면 30이다 (이미 동작)
- [x] [정상] `FeverRule.Duration` — 값 (30, 8, 2)로 만들면 8이다 (이미 동작)
- [x] [정상] `FeverRule.DamageMultiplier` — 값 (30, 8, 2)로 만들면 2다 (이미 동작)

### 경계
- [x] [경계] `FeverRule.Validate` — 값 (30, 8, 0.5)이면 빈 목록이다 (1 미만 배율은 막지 않음)
- [x] [경계] `FeverRule.Validate` — 값 (1, 0.01f, 0.01)이면 빈 목록이다 (0 바로 위)
- [x] [경계] `FeverRule.Validate` — 값 (30, 0f, 2)이면 `Duration` 하나만 알린다 (0은 막음)
- [x] [경계] `FeverRule` 생성자 — 값 (30, 8, 0.5)로 만들어도 예외가 나지 않는다 (이미 동작)

### 예외
- [x] [예외] `FeverRule.Validate` — 값 (0, 8, 2)이면 `ClicksToFever` 하나만 알린다
- [x] [예외] `FeverRule.Validate` — 값 (0, 0, 0)이면 세 항목을 모두 알린다
- [x] [예외] `FeverRule.Validate` — 값 (30, 8, -1)이면 `DamageMultiplier` 하나만 알린다
- [x] [예외] `FeverRule` 생성자 — 값 (30, -1, 2)로 만들면 `ArgumentException`이 나고 메시지에 `Duration`이 들어 있다
- [x] [예외] `FeverRule` 생성자 — 값 (0, 0, 0)으로 만들면 `ArgumentException` 하나의 메시지에 세 항목 이름이 모두 들어 있다

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| (30, 8, 2) `Validate`: 빈 목록 | [정상] `FeverRule.Validate` |
| (0, 8, 2) `Validate`: `ClicksToFever` 하나만 | [예외] `FeverRule.Validate` (0, 8, 2) |
| (0, 0, 0) `Validate`: 세 항목 모두 | [예외] `FeverRule.Validate` (0, 0, 0) |
| (30, -1, 2) 생성: `ArgumentException`, 메시지에 `Duration` | [예외] `FeverRule` 생성자 (30, -1, 2) |
| (30, 8, 0.5) `Validate`: 빈 목록 | [경계] `FeverRule.Validate` (30, 8, 0.5) |
| (30, 8, 2) 생성: 세 값 그대로 | [정상] `ClicksToFever`, `Duration`, `DamageMultiplier` |

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play나 기기 빌드로 확인한다.

- [ ] Given `FeverTable`의 `Duration`을 0으로 바꾼 GameScene, When Play를 누르면, Then Console에 `Duration`이 잘못됐다고 적힌 예외가 남는다. (확인 뒤 8로 되돌린다)
- [ ] Given `FeverManager`에 `FeverTable`을 연결하지 않은 GameScene, When Play를 누르면, Then Console에 표가 연결되지 않았다는 예외가 남는다. (확인 뒤 다시 연결한다)
- [ ] Given `FeverManager` 오브젝트를 끈 GameScene, When 카피바라를 누르고 오리 공격을 기다리면, Then 골드가 1배로 오르고 Console에 `NullReferenceException`이 없다. (확인 뒤 다시 켠다)
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 4 / 경계 4 / 예외 5, 이미 동작 4 |
| Red | OK | 새 테스트 13: 구현 없음 7, 아직 안 함 2, 이미 동작 4 |
| Green | OK | 1번째 시도, 204/204 통과 |
| 화면 연결 | OK | 1바퀴, 스크립트 3 + 문서 1 / 에셋 0 |
| Play 확인 | 건너뜀 | 사용자 지시 |
| 검증 | OK | EditMode 6/6 충족, Play 4개는 코드·호출 경로만 확인(눌러 보지 않음) |
| Refactor | OK | 고칠 것 0, 범위 밖 1 |

### 사람이 Play로 볼 것

에이전트가 Play에서 눌러 보지 못했다. 예외가 Console까지 나가는 경로와 `FeverManager`가 없을 때의 1배 처리는 검증이 코드로 확인했다.

- [ ] Given `FeverTable`의 `Duration`을 0으로 바꾼 GameScene, When Play를 누르면, Then Console에 `Duration`이 잘못됐다고 적힌 예외가 남는다. (확인 뒤 8로 되돌린다)
- [ ] Given `FeverManager`에 `FeverTable`을 연결하지 않은 GameScene, When Play를 누르면, Then Console에 표가 연결되지 않았다는 예외가 남는다. (확인 뒤 다시 연결한다)
- [ ] Given `FeverManager` 오브젝트를 끈 GameScene, When 카피바라를 누르고 오리 공격을 기다리면, Then 골드가 1배로 오르고 Console에 `NullReferenceException`이 없다. (확인 뒤 다시 켠다)
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

위 첫 두 조건은 `Awake`가 예외로 끝나 `_fever`가 null인 채 남으므로, 첫 예외 뒤에 `NullReferenceException`이 Console에 이어서 뜰 수 있다. 첫 예외만 읽으면 된다.

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [예외] `FeverRule.Validate` — 값 (0, 0, 0)이면 각 메시지에 `ClicksToFever`, `Duration`, `DamageMultiplier`가 하나씩 들어 있다
- [ ] [경계] `FeverRule.Validate` — 값 (-1, 8, 2)는 `ClicksToFever` 하나만, (30, 8, 0)은 `DamageMultiplier` 하나만 알린다
- [ ] [경계] `FeverRule.Validate` — 값 (30, `float.PositiveInfinity`, 2)이면 빈 목록이다 (지금 코드는 Infinity를 막지 않는다. 막을지 기획 확인 필요)

### 범위 밖에서 찾은 것 (Refactor)

- `FeverManager.Awake`가 예외로 끝나면 `_fever`가 null인 채 남아 `Update`(`_fever.Tick`)와 `AddClick`이 `NullReferenceException`을 낸다. 동작을 바꾸는 새 검사가 필요해 리팩터링 범위 밖이다. 어떻게 할지는 기획이 정할 일이다.

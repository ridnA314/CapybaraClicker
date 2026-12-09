# 이슈 4. 8초 뒤 피버 끝과 다시 충전

- 기준: [issues.md](issues.md) 이슈 4, [prd.md](prd.md), [spec.md](spec.md)

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `Fever` (고침) | class (엔티티). `Tick`을 더한다 | `Assets/01_Script/InGame/Fever/4.Domain/Fever.cs` |
| `FeverManager` (고침) | MonoBehaviour. `[DefaultExecutionOrder(-100)]`와 `Update`를 더한다 (EditMode 대상 아님) | `Assets/01_Script/InGame/Fever/3.Manager/FeverManager.cs` |

### 선언

```csharp
public class Fever : IReadOnlyFever
{
    // 지난 시간만큼 피버 남은 시간을 줄인다. 0 이하가 되면 RemainingTime 0, ClickCount 0인 충전 중으로 바꾼다. 넘친 시간은 버린다. 바뀌었으면 true.
    public bool Tick(float deltaTime);
}

// 클래스에 붙이는 특성. 공격보다 먼저 돌게 한다 (ADR-007).
[DefaultExecutionOrder(-100)]
public class FeverManager : SingletonBehaviour<FeverManager>
{
    // _fever.Tick(Time.deltaTime)이 true이면 OnFeverChanged를 낸다.
    private void Update();
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `Fever.Tick` | `deltaTime <= 0` | `false`를 돌려주고 상태를 바꾸지 않음 |
| `Fever.Tick` | 충전 중 | `false`를 돌려주고 `ClickCount`를 바꾸지 않음 |
| `Fever.Tick` | `deltaTime`이 남은 시간 이상 | 충전 중으로 바꾸고 `true` (넘친 시간은 버림) |

가정: 이슈 1~3의 승인된 시그니처는 바꾸지 않는다. `IReadOnlyFever`에는 아무것도 더하지 않는다. 예외는 던지지 않는다. `FeverManager.Update`의 `_fever`가 `null`인 경우는 이슈 5에서 다룬다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`. 기본 피버는 `new Fever(new FeverRule(30, 8f, 2))`, "피버를 시작한 피버"는 `AddClick()`을 30번 한 피버다.

### 정상
- [x] [정상] `Fever.Tick` — 피버를 시작한 피버에서 `Tick(2f)`를 하면 `true`를 돌려준다
- [x] [정상] `Fever.RemainingTime` — 피버를 시작한 피버에서 `Tick(2f)`를 하면 6이다
- [x] [정상] `Fever.GaugeRatio` — 피버를 시작한 피버에서 `Tick(2f)`를 하면 0.75다
- [x] [정상] `Fever.GaugePercent` — 피버를 시작한 피버에서 `Tick(2f)`를 하면 75다
- [x] [정상] `Fever.AddClick` — 피버가 끝난 피버에서 30번 하면 다시 피버가 시작된다 (`IsActive`가 `true`)

### 경계
- [x] [경계] `Fever.IsActive` — 피버를 시작한 피버에서 `Tick(7.99f)`를 하면 `true`다
- [x] [경계] `Fever.IsActive` — 피버를 시작한 피버에서 `Tick(8f)`를 하면 `false`다
- [x] [경계] `Fever.Tick` — 피버를 시작한 피버에서 `Tick(8f)`를 하면 `true`를 돌려준다
- [x] [경계] `Fever.ClickCount` — 피버를 시작한 피버에서 `Tick(8f)`를 하면 0이다
- [x] [경계] `Fever.DamageMultiplier` — 피버를 시작한 피버에서 `Tick(8f)`를 하면 1이다
- [x] [경계] `Fever.GaugePercent` — 피버를 시작한 피버에서 `Tick(8f)`를 하면 0이다
- [x] [경계] `Fever.IsActive` — 피버를 시작한 피버에서 `Tick(4f)`를 두 번 하면 `false`다
- [x] [경계] `Fever.IsActive` — 피버를 시작한 피버에서 `Tick(100f)`를 하면 `false`다 (넘친 시간은 버림)
- [x] [경계] `Fever.ClickCount` — 피버를 시작한 피버에서 `Tick(100f)`를 한 뒤 `AddClick()`을 하면 1이다
- [x] [경계] `Fever.IsActive` — 피버를 시작한 피버에서 `Tick(100f)`를 한 뒤 `AddClick()`을 하면 `false`다

### 예외
- [x] [예외] `Fever.Tick` — 클릭 10번 한 충전 중 피버에서 `Tick(5f)`를 하면 `false`를 돌려준다
- [x] [예외] `Fever.ClickCount` — 클릭 10번 한 충전 중 피버에서 `Tick(5f)`를 해도 10 그대로다
- [x] [예외] `Fever.Tick` — 피버를 시작한 피버에서 `Tick(0f)`를 하면 `false`를 돌려준다
- [x] [예외] `Fever.Tick` — 피버를 시작한 피버에서 `Tick(-1f)`를 하면 `false`를 돌려준다
- [x] [예외] `Fever.RemainingTime` — 피버를 시작한 피버에서 `Tick(0f)`와 `Tick(-1f)`를 해도 8 그대로다

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| `Tick(2f)`: `true`, `RemainingTime` 6, `GaugeRatio` 0.75, `GaugePercent` 75 | [정상] `Fever.Tick`, `RemainingTime`, `GaugeRatio`, `GaugePercent` (2f) |
| `Tick(7.99f)`: 아직 `IsActive` | [경계] `Fever.IsActive` (7.99f) |
| `Tick(8f)`: `IsActive` false, 클릭 수 0, `DamageMultiplier` 1, `GaugePercent` 0 | [경계] `Fever.IsActive`, `ClickCount`, `DamageMultiplier`, `GaugePercent` (8f) |
| `Tick(100f)` 뒤 `AddClick()`: 충전 중, 클릭 수 1 | [경계] `Fever.ClickCount`, [경계] `Fever.IsActive` (100f 뒤) |
| 충전 중 `Tick(5f)`: `false`, 클릭 수 10 | [예외] `Fever.Tick`, [예외] `Fever.ClickCount` |
| `Tick(0f)`, `Tick(-1f)`: 둘 다 `false`, `RemainingTime` 8 | [예외] `Fever.Tick` 두 개, [예외] `Fever.RemainingTime` |
| 끝난 뒤 `AddClick()` 30번: 다시 피버 시작 | [정상] `Fever.AddClick` |

더한 시나리오: `Tick(8f)`의 반환값, `Tick(4f)` 두 번 누적, `Tick(100f)` 뒤 `IsActive`. 완료 조건에 더하자고 제안하는 것: 없음. 이미 동작하는 시나리오: 없음 (`Tick`이 없어 모두 아직 동작하지 않는다).

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play나 기기 빌드로 확인한다.

- [ ] Given 피버가 시작된 GameScene, When 지켜보면, Then 게이지와 `Percent`가 약 8초 동안 `100%`에서 `0%`로 줄어든다.
- [ ] Given 피버가 시작된 GameScene, When 약 8초가 지나면, Then 배너가 꺼지고 `Fill`이 원래 스프라이트로 바뀌며 `0%`가 된다.
- [ ] Given 피버가 끝난 상태, When 카피바라를 누르면, Then 대미지 숫자가 클릭 파워 그대로이고 게이지가 `3%`가 된다.
- [ ] Given 피버 중, When Editor의 Pause를 눌러 몇 초 기다렸다가 다시 풀면, Then 남은 게이지가 멈췄던 자리에서 이어서 줄어든다.
- [ ] Given 피버 중 앱을 백그라운드로 보냈다가 돌아온 상태, When 게이지를 보면, Then 내려가기 전의 남은 시간에서 이어서 줄어든다 (기기 빌드에서 확인).
- [ ] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 5 / 경계 10 / 예외 5, 이미 동작 0 |
| Red | OK | 새 테스트 20: 구현 없음 20 |
| Green | OK | 1번째 시도, 191/191 통과 |
| 화면 연결 | OK | 1바퀴, 스크립트 1 + 문서 1 / 에셋 0 (`FeverManager`에 `[DefaultExecutionOrder(-100)]`와 `Update`) |
| Play 확인 | 건너뜀 | 사용자 지시 |
| 검증 | OK | EditMode 7/7 충족, Play 6개는 코드·호출 경로만 확인(눌러 보지 않음) |
| Refactor | OK | 1개 중 1개, 건너뜀 0 |

### 사람이 Play로 볼 것

에이전트가 Play에서 눌러 보지 못했다. `FeverManager.Update` → `Fever.Tick` → `OnFeverChanged` → `UI_FeverGauge` 경로와 `Time.deltaTime`(게임 시간) 사용은 검증이 코드로 확인했다.

- [ ] Given 피버가 시작된 GameScene, When 지켜보면, Then 게이지와 `Percent`가 약 8초 동안 `100%`에서 `0%`로 줄어든다.
- [ ] Given 피버가 시작된 GameScene, When 약 8초가 지나면, Then 배너가 꺼지고 `Fill`이 원래 스프라이트로 바뀌며 `0%`가 된다.
- [ ] Given 피버가 끝난 상태, When 카피바라를 누르면, Then 대미지 숫자가 클릭 파워 그대로이고 게이지가 `3%`가 된다.
- [ ] Given 피버 중, When Editor의 Pause를 눌러 몇 초 기다렸다가 다시 풀면, Then 남은 게이지가 멈췄던 자리에서 이어서 줄어든다.
- [ ] Given 피버 중 앱을 백그라운드로 보냈다가 돌아온 상태, When 게이지를 보면, Then 내려가기 전의 남은 시간에서 이어서 줄어든다. (**기기 빌드에서만 확인할 수 있다.** 피버를 시작해 게이지가 절반쯤일 때 홈 버튼으로 백그라운드에 10초 이상 두었다가 돌아온다)
- [ ] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [경계] `Fever.Tick` — `Tick(7.99f)` 뒤 `RemainingTime`이 약 0.01이고, 이어서 `Tick(0.01f)`를 하면 `IsActive`가 `false`다
- [ ] [경계] `Fever.Tick` — 피버가 끝난 직후 두 번째 `Tick(1f)`는 `false`를 돌려주고 `ClickCount`가 0 그대로다
- [ ] [경계] `Fever.Tick` — `Tick(float.NaN)`을 하면 `false`를 돌려주고 `RemainingTime`이 8이다 (Refactor가 `deltaTime` 검사를 고쳤는지 확인)
- [ ] [경계] `Fever.GaugeRatio` — 피버를 시작한 피버에서 `Tick(8f)`를 하면 0이다
- [ ] [정상] `Fever.Tick` — 규칙 (10, 4, 3)에서도 `Tick(1f)`로 `RemainingTime` 3, `GaugePercent` 75다 (기획 값을 박지 않았는지)

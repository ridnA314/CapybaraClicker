# 이슈 2. 30번째 클릭에서 피버 시작

- 기준: [issues.md](issues.md) 이슈 2, [prd.md](prd.md), [spec.md](spec.md)

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `Fever` (고침) | class (엔티티). `RemainingTime`, `IsActive`, `ToPercent(float, float)`를 더하고 `AddClick`, `GaugeRatio`, `GaugePercent`를 바꾼다 | `Assets/01_Script/InGame/Fever/4.Domain/Fever.cs` |
| `IReadOnlyFever` (고침) | interface. `RemainingTime`, `IsActive`를 더한다 | `Assets/01_Script/InGame/Fever/4.Domain/IReadOnlyFever.cs` |
| `UI_FeverGauge` (고침) | MonoBehaviour. `_banner`, `_chargingSprite`, `_feverSprite`를 더한다 | `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` |
| `FeverManager` | 바꿀 것 없음 (`AddClick()`이 `true`일 때 이벤트를 내므로 피버 시작도 알린다) | - |

### 선언

```csharp
// 피버 상태를 읽기만 하는 약속. 이슈 1의 멤버에 아래 둘을 더한다.
public interface IReadOnlyFever
{
    // 피버 남은 시간(초). 충전 중에는 0.
    float RemainingTime { get; }

    // 피버 중인가 (RemainingTime > 0).
    bool IsActive { get; }
}

public class Fever : IReadOnlyFever
{
    // 피버 남은 시간(초). 충전 중에는 0.
    public float RemainingTime { get; private set; }

    // 피버 중인가 (RemainingTime > 0).
    public bool IsActive { get; }

    // (바뀜) 충전 중이면 클릭 수/ClicksToFever, 피버 중이면 RemainingTime/Duration.
    public float GaugeRatio { get; }

    // (바뀜) 충전 중이면 ToPercent(ClickCount, ClicksToFever), 피버 중이면 ToPercent(RemainingTime, Duration).
    public int GaugePercent { get; }

    // (바뀜) 피버 중이면 아무것도 바꾸지 않고 false. 충전 중이면 클릭 수를 1 늘리고,
    // 클릭 수가 ClicksToFever에 닿으면 클릭 수 0, RemainingTime = Duration으로 피버를 시작한다. 충전 중에는 true.
    public bool AddClick();

    // value × 100 / max를 정수로 버리고 0~100으로 자른다.
    public static int ToPercent(float value, float max);
}

// UI_FeverGauge에 더하는 칸. 그리기에서 IsActive에 따라 스프라이트와 배너를 바꾼다.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private GameObject _banner;
    [SerializeField] private Sprite _chargingSprite;
    [SerializeField] private Sprite _feverSprite;
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `Fever.AddClick` | 피버 중 | `false`를 돌려주고 `ClickCount`와 `RemainingTime`을 바꾸지 않음 |
| `Fever.ToPercent(float, float)` | `value < 0` | 0 |
| `Fever.ToPercent(float, float)` | `value > max` | 100 |
| `Fever.ToPercent(float, float)` | `max <= 0` | 이 이슈에서 정하지 않는다 (규칙 값 검사는 이슈 5) |

가정: 이슈 1의 승인된 시그니처는 바꾸지 않는다. `Tick`, `DamageMultiplier`는 이슈 3, 4에서 더한다. `ToPercent(int, int)`는 이슈 1에서 만들어 이미 있다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`. 기본 피버는 `new Fever(new FeverRule(30, 8f, 2))`다.

### 정상
- [x] [정상] `Fever.IsActive` — 새로 만든 피버면 `false`다
- [x] [정상] `Fever.RemainingTime` — 새로 만든 피버면 0이다
- [x] [정상] `Fever.IsActive` — `AddClick()`을 30번 하면 `true`다
- [x] [정상] `Fever.ClickCount` — `AddClick()`을 30번 하면 0이다
- [x] [정상] `Fever.RemainingTime` — `AddClick()`을 30번 하면 8이다
- [x] [정상] `Fever.GaugePercent` — `AddClick()`을 30번 하면 100이다 (이미 동작)

### 경계
- [x] [경계] `Fever.IsActive` — `AddClick()`을 29번 하면 `false`다
- [x] [경계] `Fever.AddClick` — 29번 한 뒤 30번째를 하면 `true`를 돌려준다 (이미 동작)
- [x] [경계] `Fever.ToPercent` — `(6f, 8f)`이면 75다
- [x] [경계] `Fever.ToPercent` — `(0f, 8f)`이면 0이다
- [x] [경계] `Fever.ToPercent` — int `(29, 30)`이면 96이다 (이미 동작)

### 예외
- [x] [예외] `Fever.AddClick` — 피버 중에 부르면 `false`를 돌려준다
- [x] [예외] `Fever.ClickCount` — 피버 중에 `AddClick()`을 해도 0 그대로다
- [x] [예외] `Fever.RemainingTime` — 피버 중에 `AddClick()`을 해도 8 그대로다
- [x] [예외] `Fever.ToPercent` — `(-1f, 8f)`이면 0으로 잘린다 (예외를 던지지 않는다)
- [x] [예외] `Fever.ToPercent` — `(9f, 8f)`이면 100으로 잘린다 (예외를 던지지 않는다)

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| 새 피버: `IsActive` false, `RemainingTime` 0 | [정상] `Fever.IsActive`, [정상] `Fever.RemainingTime` (생성 직후) |
| 30번 `AddClick()`: `IsActive` true, 클릭 수 0, `RemainingTime` 8, `GaugePercent` 100 | [정상] `Fever.IsActive`, `Fever.ClickCount`, `Fever.RemainingTime`, `Fever.GaugePercent` (30번) |
| 피버 중 `AddClick()`: `false`, 클릭 수와 `RemainingTime` 그대로 | [예외] `Fever.AddClick`, `Fever.ClickCount`, `Fever.RemainingTime` |
| `ToPercent` `(6f, 8f)`, `(0f, 8f)`, `(-1f, 8f)`, `(9f, 8f)` → 75, 0, 0, 100 | [경계] `Fever.ToPercent` 두 개, [예외] `Fever.ToPercent` 두 개 |
| 회귀: 기존 테스트 전체 | 이슈 1의 테스트 (float 오버로드를 더해도 int `ToPercent` 호출이 그대로인지: [경계] `Fever.ToPercent` int `(29, 30)`) |

더한 시나리오: 29번에서는 피버가 아님, 30번째 `AddClick`의 반환값, int `ToPercent` 회귀. 완료 조건에 더하자고 제안하는 것: 없음.

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play나 기기 빌드로 확인한다.

- [ ] Given 29번 누른 GameScene, When 카피바라를 한 번 더 누르면, Then 「FEVER MODE」 배너가 켜지고 `Fill`이 피버용 스프라이트로 가득 차며 `100%`가 보인다.
- [ ] Given 피버가 시작된 상태, When 카피바라를 여러 번 누르면, Then 게이지와 `100%`가 바뀌지 않는다.
- [ ] Given 29번 누른 상태, When 화면을 보면, Then 배너가 꺼져 있고 `Fill`은 원래 스프라이트다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 6 / 경계 5 / 예외 5, 이미 동작 3 |
| Red | OK | 새 테스트 16: 구현 없음 10, 아직 안 함 3, 이미 동작 3 (처음엔 이미 동작 2개에 표시가 빠져 STOP했고, 표시를 단 뒤 이어서 진행) |
| Green | OK | 1번째 시도, 165/165 통과 |
| 화면 연결 | OK | 1바퀴, 스크립트 1 / 에셋 1 |
| Play 확인 | 건너뜀 | 사용자 지시 |
| 검증 | OK | EditMode 4/4 충족, Play 4개는 코드·연결만 확인(눌러 보지 않음) |
| Refactor | OK | 1개 중 1개, 건너뜀 0 |

### 사람이 Play로 볼 것

에이전트가 Play에서 눌러 보지 못했다. 코드와 씬 연결(`_banner`, `_chargingSprite`, `_feverSprite`의 GUID)은 검증이 확인했다.

- [ ] Given 29번 누른 GameScene, When 카피바라를 한 번 더 누르면, Then 「FEVER MODE」 배너가 켜지고 `Fill`이 피버용 스프라이트로 가득 차며 `100%`가 보인다.
- [ ] Given 피버가 시작된 상태, When 카피바라를 여러 번 누르면, Then 게이지와 `100%`가 바뀌지 않는다.
- [ ] Given 29번 누른 상태, When 화면을 보면, Then 배너가 꺼져 있고 `Fill`은 원래 스프라이트다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [경계] `Fever.GaugeRatio` — 피버를 시작한 직후 1이다
- [ ] [경계] `Fever.AddClick` — 규칙 (1, 8, 2)이면 첫 클릭에서 피버가 시작된다 (30이 코드에 박히지 않았는지)
- [ ] [경계] `Fever.AddClick` — `Duration`을 5f로 만들면 30번 뒤 `RemainingTime`이 5다
- [ ] [경계] `Fever.ToPercent(float, float)` — (7.99f, 8f)이면 99다
- [ ] [예외] `Fever.AddClick` — 피버 중에 여러 번 불러도 모두 `false`이고 `GaugePercent`가 100 그대로다

# 이슈 1. 수동 클릭으로 피버 게이지 채우기

- 기준: [issues.md](issues.md) 이슈 1, [prd.md](prd.md), [spec.md](spec.md)

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `FeverRule` | readonly struct (값 객체) | `Assets/01_Script/InGame/Fever/4.Domain/FeverRule.cs` |
| `IReadOnlyFever` | interface (읽기 전용 약속) | `Assets/01_Script/InGame/Fever/4.Domain/IReadOnlyFever.cs` |
| `Fever` | class (엔티티) | `Assets/01_Script/InGame/Fever/4.Domain/Fever.cs` |
| `FeverTableSO` | ScriptableObject (기획 값 표) | `Assets/01_Script/InGame/Fever/4.Domain/FeverTableSO.cs` |
| `FeverManager` | MonoBehaviour (`SingletonBehaviour`) | `Assets/01_Script/InGame/Fever/3.Manager/FeverManager.cs` |
| `UI_FeverGauge` | MonoBehaviour | `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` |
| `Capybara` (고침) | `Hit`에서 수동이면 `FeverManager.Instance.AddClick()` 호출 | `Assets/01_Script/InGame/Capybara/Capybara.cs` |
| (에셋) | 기획 값 | `Assets/07_Data/FeverTable.asset` |

### 선언

```csharp
// 피버 규칙 값 세 개를 든 값 객체. 값 검사는 이슈 5에서 더한다.
public readonly struct FeverRule
{
    // 세 값을 그대로 든다. 이 이슈에서는 검사하지 않는다.
    public FeverRule(int clicksToFever, float duration, double damageMultiplier);

    // 피버까지 필요한 수동 클릭 수.
    public int ClicksToFever { get; }

    // 피버 지속 시간(초).
    public float Duration { get; }

    // 피버 중 대미지 배율.
    public double DamageMultiplier { get; }
}

// 피버 상태를 읽기만 하는 약속. 상태를 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyFever
{
    // 쌓인 수동 클릭 수.
    int ClickCount { get; }

    // 게이지 비율(0~1).
    float GaugeRatio { get; }

    // 게이지 정수 퍼센트(0~100).
    int GaugePercent { get; }
}

// 쌓인 클릭 수를 들고 있는 피버 엔티티.
public class Fever : IReadOnlyFever
{
    // 규칙을 받아 클릭 수 0인 상태로 만든다.
    public Fever(FeverRule rule);

    // 쌓인 수동 클릭 수.
    public int ClickCount { get; private set; }

    // 클릭 수 / ClicksToFever.
    public float GaugeRatio { get; }

    // ToPercent(ClickCount, ClicksToFever).
    public int GaugePercent { get; }

    // 클릭 수를 1 늘리고 true를 돌려준다. (30번째 클릭의 처리는 이슈 2)
    public bool AddClick();

    // value × 100 / max를 정수 나눗셈으로 계산하고 0~100으로 자른다.
    public static int ToPercent(int value, int max);
}

// 피버 기획 값 표 ScriptableObject. 읽기 프로퍼티만 내어 준다.
[CreateAssetMenu(fileName = "FeverTable", menuName = "CapybaraClicker/Fever Table")]
public class FeverTableSO : ScriptableObject
{
    [SerializeField] private int _clicksToFever = 30;
    [SerializeField] private float _duration = 8f;
    [SerializeField] private double _damageMultiplier = 2;

    public int ClicksToFever { get; }
    public float Duration { get; }
    public double DamageMultiplier { get; }
}

// Fever를 들고 상태를 바꾸는 유일한 입구. 바뀌면 이벤트로 알린다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverTableSO _table;

    // 바깥에는 읽기 전용으로만 내어 준다.
    public IReadOnlyFever Fever { get; }

    // 상태가 바뀔 때마다 낸다.
    public event Action<IReadOnlyFever> OnFeverChanged;

    // base.Awake() 뒤에 표의 값으로 new Fever(new FeverRule(...))을 만든다.
    protected override void Awake();

    // _fever.AddClick()이 true이면 이벤트를 낸다.
    public void AddClick();
}

// 피버 게이지를 그리는 화면. Start에서 한 번 그리고 이벤트가 올 때 다시 그린다.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _percentText;
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `Fever.ToPercent` | `value < 0` | 0 |
| `Fever.ToPercent` | `value > max` | 100 |
| `Fever.ToPercent` | `max <= 0` | 이 이슈에서 정하지 않는다 (규칙 값 검사는 이슈 5가 `FeverRule`에서 막는다) |
| `FeverRule` 생성자 | 0 이하 값 | 막지 않는다 (이슈 5에서 `ArgumentException`) |
| `Fever.AddClick` | 충전 중 | `true`를 돌려주고 `ClickCount`가 1 늘어난다 |
| `FeverManager.AddClick` | `_fever.AddClick()`이 `false` | 이벤트를 내지 않는다 (이 이슈에서는 `false`가 나오지 않는다) |
| `UI_FeverGauge` | `FeverManager.Instance == null` | 이 이슈에서 정하지 않는다 (이슈 5, 가정) |

가정: 30번째 클릭에서 일어나는 일은 이슈 2, 규칙 값 검사와 `_table == null` 예외는 이슈 5에서 다룬다. `ToPercent`의 float 중복 정의는 이슈 2에서 더한다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`. 기본 피버는 `new Fever(new FeverRule(30, 8f, 2))`다.

### 정상
- [x] [정상] `Fever` 생성자 — 규칙 (30, 8, 2)로 만들면 `ClickCount`가 0이다
- [x] [정상] `Fever.GaugeRatio` — 새로 만든 피버면 0이다
- [x] [정상] `Fever.GaugePercent` — 새로 만든 피버면 0이다
- [x] [정상] `Fever.AddClick` — 새로 만든 피버에서 한 번 부르면 `true`를 돌려준다
- [x] [정상] `Fever.AddClick` — 새로 만든 피버에서 한 번 부르면 `ClickCount`가 1이다
- [x] [정상] `Fever.GaugeRatio` — `AddClick()`을 15번 하면 0.5다
- [x] [정상] `Fever.GaugePercent` — `AddClick()`을 15번 하면 50이다

### 경계
- [x] [경계] `Fever.AddClick` — 29번 하면 `ClickCount`가 29다
- [x] [경계] `Fever.GaugePercent` — 29번 하면 96이다
- [x] [경계] `Fever.ToPercent` — `(29, 30)`이면 96이다
- [x] [경계] `Fever.ToPercent` — `(0, 30)`이면 0이다
- [x] [경계] `Fever.ToPercent` — `(30, 30)`이면 100이다
- [x] [경계] `Fever.ToPercent` — `(3, 10)`이면 30이다 (정수 나눗셈이라 29가 아니다)

### 예외
- [x] [예외] `Fever.ToPercent` — `(-1, 30)`이면 0으로 잘린다 (예외를 던지지 않는다)
- [x] [예외] `Fever.ToPercent` — `(31, 30)`이면 100으로 잘린다 (예외를 던지지 않는다)

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| 새 피버의 상태: 클릭 수 0, `GaugeRatio` 0, `GaugePercent` 0 | [정상] `Fever` 생성자, [정상] `Fever.GaugeRatio`, [정상] `Fever.GaugePercent` (생성 직후) |
| `AddClick()` 한 번: `true`, 클릭 수 1 | [정상] `Fever.AddClick` (`true`), [정상] `Fever.AddClick` (`ClickCount` 1) |
| `AddClick()` 15번: `GaugeRatio` 0.5, `GaugePercent` 50 | [정상] `Fever.GaugeRatio`, [정상] `Fever.GaugePercent` (15번) |
| `AddClick()` 29번: 클릭 수 29, `GaugePercent` 96 | [경계] `Fever.AddClick`, [경계] `Fever.GaugePercent` |
| `ToPercent` `(29, 30)`, `(0, 30)`, `(30, 30)` → 96, 0, 100 | [경계] `Fever.ToPercent` 세 개 |
| `ToPercent` `(3, 10)` → 30 | [경계] `Fever.ToPercent` (3, 10) |
| `ToPercent` `(-1, 30)`, `(31, 30)` → 0, 100 | [예외] `Fever.ToPercent` 두 개 |

더한 시나리오: 없음. 완료 조건에 더하자고 제안하는 것: 없음.

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play나 기기 빌드로 확인한다.

- [x] Given 로그인한 뒤 GameScene, When 화면을 보면, Then 상단 바 바로 아래, 카피바라 위에 피버 게이지가 비어 있고 `0%`가 보인다.
- [x] Given GameScene, When 카피바라를 한 번 누르면, Then 게이지가 조금 차고 `Percent`가 `3%`가 된다.
- [x] Given GameScene, When 카피바라를 15번 누르면, Then 게이지가 절반 차고 `50%`가 보인다.
- [ ] Given GameScene, When 카피바라를 누르지 않고 오리가 몇 번 공격할 때까지 기다리면, Then 골드는 오르지만 게이지와 `Percent`는 그대로다.
- [ ] Given GameScene, When 카피바라 밖의 빈 곳을 누르면, Then 게이지가 오르지 않는다.
- [ ] Given 게이지가 반쯤 찬 상태, When 한참 기다리면, Then 게이지가 줄지 않는다.
- [ ] Given 세로 화면(1080×2400) Game 뷰, When 게이지를 보면, Then 상단 바와 카피바라에 겹치지 않는다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 7 / 경계 6 / 예외 2, 이미 동작 0 |
| Red | OK | 새 테스트 15: 구현 없음 15 |
| Green | OK | 1번째 시도, 149/149 통과 |
| 화면 연결 | OK | 스크립트 3 + 문서 1 / 에셋 4 (`FeverTableSO`는 stub이라 한 번 STOP한 뒤 사람이 요청해 채움) |
| Play 확인 | 건너뜀 | 사용자 지시. Unity에서 `simulate_pointer` 입력이 전달되지 않아 두 번 STOP한 뒤 건너뛰기로 함 |
| 검증 | OK | EditMode 7/7 충족, Play 8개는 코드·연결만 확인(눌러 보지 않음) |
| Refactor | OK | 1개 중 1개, 건너뜀 0 |

### 사람이 Play로 볼 것

에이전트가 Play에서 눌러 보지 못했다. 코드와 씬·프리팹 연결은 검증이 확인했다.

- [x] Given 로그인한 뒤 GameScene, When 화면을 보면, Then 상단 바 바로 아래, 카피바라 위에 피버 게이지가 비어 있고 `0%`가 보인다.
- [x] Given GameScene, When 카피바라를 한 번 누르면, Then 게이지가 조금 차고 `Percent`가 `3%`가 된다.
- [x] Given GameScene, When 카피바라를 15번 누르면, Then 게이지가 절반 차고 `50%`가 보인다.
- [ ] Given GameScene, When 카피바라를 누르지 않고 오리가 몇 번 공격할 때까지 기다리면, Then 골드는 오르지만 게이지와 `Percent`는 그대로다.
- [ ] Given GameScene, When 카피바라 밖의 빈 곳을 누르면, Then 게이지가 오르지 않는다.
- [ ] Given 게이지가 반쯤 찬 상태, When 한참 기다리면, Then 게이지가 줄지 않는다.
- [ ] Given 세로 화면(1080×2400) Game 뷰, When 게이지를 보면, Then 상단 바와 카피바라에 겹치지 않는다. (게이지 위치는 YAML만으로 겹침 여부를 알 수 없다)
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [경계] `Fever.GaugeRatio` — `AddClick()`을 29번 하면 29/30(약 0.9667)이다
- [ ] [정상] `Fever.AddClick` — 규칙 (10, 8, 2)로 만든 피버에서 5번 하면 `GaugePercent` 50이다 (규칙의 `ClicksToFever`를 읽는다는 확인)
- [ ] [경계] `Fever.ToPercent` — (1, 30)이면 3이다
- [ ] [경계] `Fever.ToPercent` — (`int.MaxValue`, 30)이면 예외 없이 100으로 잘린다 (Refactor에서 오버플로를 막았는지 확인)

### Play 재확인 (2026-12-09)

- 가상 마우스 입력으로 GameScene을 직접 눌러 확인했다. 확인한 것은 위에서 `[x]`로 바꿨다. 빈 곳 클릭, 게이지 유지, 1080×2400 겹침은 아직 보지 않았다.

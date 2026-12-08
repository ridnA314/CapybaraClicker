# 이슈 1. 출석 팝업 열기·닫기와 보상 표 표시

- 기준: [issues.md](issues.md) 이슈 1, [prd.md](prd.md), [spec.md](spec.md)

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `AttendanceRewardSpec` | `[Serializable]` class (기획 값 한 줄) | `Assets/01_Script/OutGame/Attendance/4.Domain/AttendanceRewardSpec.cs` |
| `AttendanceRewardTableSO` | ScriptableObject (기획 값 표) | `Assets/01_Script/OutGame/Attendance/4.Domain/AttendanceRewardTableSO.cs` |
| `AttendanceRewardTable` | sealed class (검사를 통과한 보상 표) | `Assets/01_Script/OutGame/Attendance/4.Domain/AttendanceRewardTable.cs` |
| `Attendance` | class. 이슈 1에서는 상수만 두고, 이슈 2에서 엔티티로 채운다 | `Assets/01_Script/OutGame/Attendance/4.Domain/Attendance.cs` |
| `AttendanceSlotState` | enum | `Assets/01_Script/OutGame/Attendance/4.Domain/AttendanceSlotState.cs` |
| `AttendanceManager` | MonoBehaviour (`SingletonBehaviour`) | `Assets/01_Script/OutGame/Attendance/3.Manager/AttendanceManager.cs` |
| `UI_AttendancePopup` | MonoBehaviour | `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` |
| `UI_AttendanceSlot` | MonoBehaviour | `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` |
| `UI_AttendanceButton` | MonoBehaviour | `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` |
| (에셋) | 보상 표 | `Assets/07_Data/AttendanceRewardTable.asset` |

### 선언

```csharp
// 출석 칸 하나의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceRewardSpec
{
    [SerializeField] private CurrencyType _currencyType = CurrencyType.Gem;
    [SerializeField] private double _amount = 1;

    // Unity 직렬화와 Inspector가 쓰는 기본 생성자.
    public AttendanceRewardSpec();

    // 테스트에서 값을 정해 만들 때 쓰는 생성자. 검사는 하지 않는다.
    public AttendanceRewardSpec(CurrencyType currencyType, double amount);

    public CurrencyType CurrencyType { get; }

    public double Amount { get; }
}
```

```csharp
// AttendanceRewardSpec 목록을 들고 있는 출석 보상 기획 값 표 ScriptableObject.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _rewards = new List<AttendanceRewardSpec>();

    public IReadOnlyList<AttendanceRewardSpec> Rewards { get; }
}
```

```csharp
// 검사를 통과한 출석 보상 표. 만들 때 잘못된 표는 만들어지지 않게 막는다.
public sealed class AttendanceRewardTable
{
    // 표의 잘못된 곳을 모두 모아 돌려준다. 잘못된 곳이 없으면 빈 목록이다.
    public static IReadOnlyList<string> Validate(IReadOnlyList<AttendanceRewardSpec> rewards);

    // 표를 검사하고, 잘못된 곳이 있으면 모두 적어 예외를 던진다.
    public AttendanceRewardTable(IReadOnlyList<AttendanceRewardSpec> rewards);

    // 칸 번호(0부터 SlotCount - 1)의 보상을 Currency로 돌려준다.
    public Currency GetReward(int slot);
}
```

```csharp
// 출석 엔티티. 이슈 1에서는 한 회차의 칸 수만 둔다.
public class Attendance
{
    // 한 회차의 칸 수. 프리팹의 Slot1~Slot7과 맞춘 값이다.
    public const int SlotCount = 7;
}
```

```csharp
// 출석 칸 하나의 표시 상태.
public enum AttendanceSlotState
{
    // 아직 차례가 아닌 칸
    Wait,
    // 오늘 받을 수 있는 칸
    Ready,
    // 이번 회차에서 이미 받은 칸
    Done
}
```

```csharp
// 출석 보상 표를 들고 칸별 보상을 내어 주는 싱글톤 클래스. (이슈 2부터 출석 상태를 더한다)
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 표가 연결됐는지 보고, 검사를 통과한 보상 표를 만든다.
    protected override void Awake();

    // 칸 번호(0부터)의 보상을 돌려준다.
    public Currency GetReward(int slot);
}
```

```csharp
// 출석 팝업을 열고 닫으며, 칸 7개에 보상과 상태를 그리는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;    // Slot1~Slot7 순서
    [SerializeField] private Button _closeButton;           // CloseButton

    // 팝업을 켜고 현재 값으로 다시 그린다.
    public void Open();

    // 팝업을 끈다.
    public void Close();
}
```

```csharp
// 출석 칸 하나에 일차·보상·상태를 그리는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;      // Day
    [SerializeField] private TextMeshProUGUI _amountText;   // Amount
    [SerializeField] private Image _coinImage;              // Coin
    [SerializeField] private Sprite _goldSprite;            // UI_ic_gold
    [SerializeField] private Sprite _gemSprite;             // UI_ic_gem
    [SerializeField] private GameObject[] _readyObjects;    // ReadyBg, Highlight, Sparkle
    [SerializeField] private GameObject[] _doneObjects;     // DoneCover, Check

    // 칸 번호(0부터)와 보상으로 "N일차", 수량, 재화 아이콘을 그린다.
    public void SetReward(int slot, Currency reward);

    // 상태에 맞게 Ready·Done 표시를 켜고 끈다.
    public void SetState(AttendanceSlotState state);
}
```

```csharp
// HUD의 출석 버튼을 누르면 출석 팝업을 여는 UI 클래스. (이슈 4에서 RedDot과 자동 열기를 더한다)
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;                // AttendanceButton
    [SerializeField] private UI_AttendancePopup _popup;     // ---UI--- 아래의 꺼 둔 팝업
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `AttendanceRewardTable.Validate` | `rewards`가 `null` | `ArgumentNullException` |
| `AttendanceRewardTable.Validate` | 칸 수가 `SlotCount`(7)가 아님 | 목록에 "칸 수" 항목 하나 |
| `AttendanceRewardTable.Validate` | 칸이 `null` | 목록에 "N일차 칸이 비어 있음" |
| `AttendanceRewardTable.Validate` | 재화 종류가 `Gold`/`Gem`이 아님 (`Count` 포함) | 목록에 "N일차 재화 종류" 항목 |
| `AttendanceRewardTable.Validate` | 수량이 0 이하이거나 NaN·무한대 | 목록에 "N일차 수량" 항목 |
| `AttendanceRewardTable.Validate` | 여러 곳이 잘못됨 | 잘못된 곳마다 항목 하나씩 모두 |
| `AttendanceRewardTable` 생성자 | `rewards`가 `null` | `ArgumentNullException` |
| `AttendanceRewardTable` 생성자 | `Validate` 결과가 비어 있지 않음 | 모든 항목을 메시지에 담은 `ArgumentException` |
| `AttendanceRewardTable.GetReward` | `slot < 0` 또는 `slot >= SlotCount` | `ArgumentOutOfRangeException` |
| `AttendanceManager.Awake` | `_rewardTable`이 비어 있음 | `InvalidOperationException` ("AttendanceRewardTableSO가 연결되지 않았습니다") |
| `AttendanceManager.Awake` | 표가 잘못됨 | `AttendanceRewardTable` 생성자의 `ArgumentException`을 그대로 올린다 |
| UI 세 클래스 | 필수 Inspector 칸이 비어 있음 | `Awake`에서 `Debug.LogError`로 오브젝트와 칸 이름을 알린다 |

### 시그니처를 정하며 결정한 것

- `AttendanceSlotState`는 이슈 2가 아니라 이슈 1에서 만든다. 칸을 Wait로 맞추는 `SetState`가 이슈 1에 필요하기 때문이다.
- 검사 규칙은 SO가 아니라 `AttendanceRewardTable`(목록을 받는 Domain 타입)에 둔다. `AttendanceManager`는 표를 만들 뿐이고, 예외는 생성자가 던진다.
- `Attendance`는 이슈 1에서 상수 `SlotCount`만 가진다.
- 수량은 `outgame.md` 규칙대로 `Currency.ToFormattedString()`으로 적는다. 3일차 골드 1,000,000은 **"1.00M"** 으로 보인다.
- `Day` 텍스트에는 **"N일차"만** 적는다. 수량은 `Amount`가 그린다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs`: `AttendanceRewardSpec`, `AttendanceRewardTable`, `AttendanceRewardTableSO`(보상 표 에셋)
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`: `Attendance.SlotCount`

"올바른 표"는 확정 보상 표 7칸이다: 젬 10 / 젬 20 / 골드 1,000,000 / 젬 50 / 젬 100 / 젬 500 / 젬 1,000.

### 정상
- [x] [정상] `AttendanceRewardSpec` 생성자 — (골드, 100)으로 만들면 `CurrencyType`은 골드, `Amount`는 100이다
- [x] [정상] `Attendance.SlotCount` — 읽으면 7이다
- [x] [정상] `AttendanceRewardTable.Validate` — 올바른 표이면 빈 목록을 돌려준다
- [x] [정상] `AttendanceRewardTable` 생성자 — 올바른 표이면 예외 없이 만들어진다
- [x] [정상] `AttendanceRewardTable.GetReward` — 올바른 표에서 칸 0이면 젬 10이다
- [x] [정상] `AttendanceRewardTable.GetReward` — 올바른 표에서 칸 2이면 골드 1,000,000이다
- [x] [정상] `AttendanceRewardTable.GetReward` — 생성자로 만든 뒤 원본 목록의 3일차 칸을 바꿔도 만들 때의 값을 돌려준다
- [x] [정상] `AttendanceRewardTable.Validate` — `07_Data`의 보상 표 에셋을 검사하면 빈 목록을 돌려준다

### 경계
- [x] [경계] `AttendanceRewardTable.GetReward` — 올바른 표에서 마지막 칸 6이면 젬 1,000이다
- [x] [경계] `AttendanceRewardTable.GetReward` — 칸 번호가 `SlotCount`(7)이면 `ArgumentOutOfRangeException`을 던진다
- [x] [경계] `AttendanceRewardTable.Validate` — 칸이 6개이면 "칸 수" 항목 하나를 돌려준다
- [x] [경계] `AttendanceRewardTable.Validate` — 칸이 8개이면 "칸 수" 항목 하나를 돌려준다
- [x] [경계] `AttendanceRewardTable.Validate` — 빈 목록이면 "칸 수" 항목 하나를 돌려준다
- [x] [경계] `AttendanceRewardTable.Validate` — 3일차 수량이 0이면 "3일차 수량" 항목 하나를 돌려준다
- [x] [경계] `AttendanceRewardTable.Validate` — 모든 칸의 수량이 1이면 빈 목록을 돌려준다
- [x] [경계] `AttendanceRewardTable.Validate` — 3일차 재화 종류가 `CurrencyType.Count`이면 "3일차 재화 종류" 항목 하나를 돌려준다
- [x] [경계] `AttendanceRewardTable.Validate` — 1일차 수량이 0이면 "1일차 수량" 항목 하나를 돌려준다
- [x] [경계] `AttendanceRewardTable.Validate` — 7일차 수량이 0이면 "7일차 수량" 항목 하나를 돌려준다

### 예외
- [x] [예외] `AttendanceRewardTable.Validate` — `null`이면 `ArgumentNullException`을 던진다
- [x] [예외] `AttendanceRewardTable.Validate` — 3일차 칸이 `null`이면 "3일차 칸이 비어 있음" 항목 하나를 돌려준다
- [x] [예외] `AttendanceRewardTable.Validate` — 3일차 수량이 음수이면 "3일차 수량" 항목 하나를 돌려준다
- [x] [예외] `AttendanceRewardTable.Validate` — 3일차 수량이 NaN이면 "3일차 수량" 항목 하나를 돌려준다
- [x] [예외] `AttendanceRewardTable.Validate` — 3일차 수량이 무한대이면 "3일차 수량" 항목 하나를 돌려준다
- [x] [예외] `AttendanceRewardTable.Validate` — 3일차 재화 종류가 `(CurrencyType)(-1)`이면 "3일차 재화 종류" 항목 하나를 돌려준다
- [x] [예외] `AttendanceRewardTable.Validate` — 칸이 6개이고 3일차 수량이 0이면 "칸 수"와 "3일차 수량" 두 항목을 모두 돌려준다
- [x] [예외] `AttendanceRewardTable` 생성자 — `null`이면 `ArgumentNullException`을 던진다
- [x] [예외] `AttendanceRewardTable` 생성자 — 칸이 6개이면 `ArgumentException`을 던진다
- [x] [예외] `AttendanceRewardTable` 생성자 — 칸이 6개이고 3일차 수량이 0이면 `ArgumentException` 메시지에 두 항목이 모두 들어 있다
- [x] [예외] `AttendanceRewardTable.GetReward` — 칸 번호가 -1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `AttendanceRewardTable.Validate` — 3일차 수량이 음의 무한대이면 "3일차 수량" 항목 하나를 돌려준다
- [x] [예외] `AttendanceRewardTable.Validate` — 3일차 재화 종류와 수량이 모두 잘못되면 "3일차 재화 종류"와 "3일차 수량" 두 항목을 모두 돌려준다
- [x] [예외] `AttendanceRewardTable.Validate` — 2일차 수량이 0이고 5일차 재화 종류가 `CurrencyType.Count`이면 "2일차 수량"과 "5일차 재화 종류" 두 항목을 모두 돌려준다
- [x] [예외] `AttendanceRewardTable.Validate` — 칸이 6개이고 3일차 칸이 `null`이면 "칸 수"와 "3일차 칸이 비어 있음" 두 항목을 모두 돌려준다

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 7칸이 모두 올바른 보상 표, When 표를 검사하면, Then 잘못된 항목이 없다. | [정상] `Validate` — 올바른 표이면 빈 목록 |
| Given 칸이 6개인 보상 표, When 표를 검사하면, Then 칸 수가 `SlotCount`와 다르다고 알린다. | [경계] `Validate` — 칸이 6개이면 "칸 수" 항목 하나 |
| Given 수량이 0인 칸이 있는 보상 표, When 표를 검사하면, Then 그 칸의 수량이 잘못됐다고 알린다. | [경계] `Validate` — 3일차 수량이 0이면 "3일차 수량" 항목 하나 / [경계] 1일차·7일차 수량 0 / [예외] 음의 무한대 |
| Given 정의되지 않은 재화 종류가 있는 보상 표, When 표를 검사하면, Then 그 칸의 재화 종류가 잘못됐다고 알린다. | [경계] `Validate` — 재화 종류가 `Count` / [예외] `Validate` — 재화 종류가 `-1` |
| Given 칸 수와 수량이 함께 잘못된 보상 표, When 표를 검사하면, Then 잘못된 항목을 모두 함께 알린다. | [예외] `Validate` — 칸 6개 + 3일차 수량 0이면 두 항목 / [예외] 생성자 — 메시지에 두 항목 / [예외] 한 칸의 재화 종류+수량 / [예외] 2일차 수량+5일차 재화 종류 / [예외] 칸 6개+3일차 `null` |

완료 조건에 직접 대응하지 않고 더한 시나리오: [정상] 원본 목록을 바꿔도 만들 때의 값 (표가 입력을 복사해 담는지), [정상] 보상 표 에셋 검사 (`07_Data` 기획 값이 깨지지 않았는지).

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play로 확인한다.

- [x] Given 로그인한 뒤 GameScene, When HUD의 `AttendanceButton`을 누르면, Then 출석 팝업이 열린다.
- [x] Given 열린 출석 팝업, When 화면을 보면, Then 7칸에 "1일차"~"7일차"와 보상 표의 재화 아이콘·수량이 보인다. 3일차는 골드 아이콘에 **1.00M**, 나머지는 젬 아이콘이다. (`issues.md`에는 아직 "1,000,000"으로 적혀 있다. 시그니처 승인 때 "1.00M"으로 정했다)
- [x] Given 열린 출석 팝업, When 화면을 보면, Then 7칸 모두 Wait 상태다 (Ready·Done 표시가 꺼져 있다).
- [x] Given 열린 출석 팝업, When `CloseButton`을 누르면, Then 팝업이 닫힌다.
- [x] Given `AttendanceManager`에 보상 표가 연결되지 않은 GameScene, When Play를 누르면, Then Console에 무엇이 잘못됐는지 적힌 예외가 남는다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

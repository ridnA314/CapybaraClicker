# 이슈 2. 오늘의 출석 보상 받기

- 기준: [issues.md](issues.md) 이슈 2, [prd.md](prd.md), [spec.md](spec.md)
- 앞 이슈: [issue-1.md](issue-1.md)의 승인된 시그니처를 바꾸지 않고 더하기만 한다.

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `LastClaimDate` | readonly struct (값 객체, 새로 만듦) | `Assets/01_Script/OutGame/Attendance/4.Domain/LastClaimDate.cs` |
| `IReadOnlyAttendance` | interface (읽기 전용 약속, 새로 만듦) | `Assets/01_Script/OutGame/Attendance/4.Domain/IReadOnlyAttendance.cs` |
| `Attendance` | class (엔티티, 이슈 1의 상수에 상태와 규칙을 더함) | `Assets/01_Script/OutGame/Attendance/4.Domain/Attendance.cs` |
| `AttendanceSlotState` | enum (이슈 1에서 만듦, 바꾸지 않음) | `Assets/01_Script/OutGame/Attendance/4.Domain/AttendanceSlotState.cs` |
| `AttendanceManager` | MonoBehaviour (`SingletonBehaviour`, 엔티티와 수령을 더함) | `Assets/01_Script/OutGame/Attendance/3.Manager/AttendanceManager.cs` |
| `ClaimAttendanceUseCase` | class (유스케이스, 새로 만듦) | `Assets/01_Script/OutGame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` |
| `UI_AttendancePopup` | MonoBehaviour (버튼·문구·칸 상태를 더함) | `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` |
| `UI_AttendanceSlot` | MonoBehaviour (이슈 1의 `SetState`를 그대로 씀, 바꾸지 않음) | `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` |

### 선언

```csharp
// 마지막 수령 날짜. 이 이슈에서는 "없음"과 "정상" 두 상태만 가진다. (이슈 6에서 "깨짐"을 더한다)
public readonly struct LastClaimDate : IEquatable<LastClaimDate>
{
    // 한 번도 받지 않은 "없음" 상태. default(LastClaimDate)와 같다.
    public static readonly LastClaimDate None;

    // 시각을 버리고 날짜만 담은 "정상" 상태를 만든다.
    public static LastClaimDate From(DateTime date);

    // 날짜가 있는("정상") 상태인지.
    public bool HasValue { get; }

    // 마지막 수령 날짜(시각 00:00:00). "없음"에서 읽으면 InvalidOperationException을 던진다.
    public DateTime Date { get; }

    // 상태와 날짜가 모두 같으면 같은 값이다.
    public bool Equals(LastClaimDate other);

    // LastClaimDate일 때만 값으로 비교한다.
    public override bool Equals(object obj);

    // 상태와 날짜를 섞은 해시.
    public override int GetHashCode();

    // 값이 같은지 본다.
    public static bool operator ==(LastClaimDate left, LastClaimDate right);

    // 값이 다른지 본다.
    public static bool operator !=(LastClaimDate left, LastClaimDate right);
}
```

```csharp
// 출석을 읽기만 하는 약속. 상태를 바꾸는 TryClaim은 넣지 않는다.
public interface IReadOnlyAttendance
{
    // 지금까지 받은 총 일수.
    int ClaimedCount { get; }

    // 마지막으로 받은 날짜.
    LastClaimDate LastClaimDate { get; }

    // 다음에 받을 칸 번호(0부터): ClaimedCount % SlotCount.
    int NextSlot { get; }

    // 오늘 날짜로 받을 수 있는지 본다.
    bool CanClaim(DateTime today);

    // 오늘 날짜 기준으로 칸(0부터)의 표시 상태를 돌려준다.
    AttendanceSlotState GetSlotState(int slot, DateTime today);
}
```

```csharp
// 받은 총 일수와 마지막 수령 날짜를 들고 수령 규칙을 맡는 출석 엔티티.
public class Attendance : IReadOnlyAttendance
{
    // 한 회차의 칸 수. 프리팹의 Slot1~Slot7과 맞춘 값이다. (이슈 1 그대로)
    public const int SlotCount = 7;

    // 한 번도 받지 않은 출석(받은 총 일수 0, 마지막 수령 날짜 없음)을 만든다. (저장된 상태로 복원하는 생성자는 이슈 3에서 더한다)
    public Attendance();

    // 지금까지 받은 총 일수.
    public int ClaimedCount { get; private set; }

    // 마지막으로 받은 날짜.
    public LastClaimDate LastClaimDate { get; private set; }

    // 다음에 받을 칸 번호(0부터): ClaimedCount % SlotCount.
    public int NextSlot { get; }

    // 오늘 날짜로 받을 수 있는지 본다. 날짜는 시각 없이 비교한다.
    public bool CanClaim(DateTime today);

    // 오늘 날짜로 받는다. 성공하면 받은 칸 번호(0부터)를 slot에 담고 받은 총 일수를 1 늘리고 마지막 수령 날짜를 오늘로 둔다.
    public bool TryClaim(DateTime today, out int slot);

    // 오늘 날짜 기준으로 칸(0부터)의 표시 상태를 돌려준다. 이번 회차에서 받은 칸은 Done, 오늘 받을 칸은 Ready, 나머지는 Wait.
    public AttendanceSlotState GetSlotState(int slot, DateTime today);
}
```

```csharp
// 출석 보상 표와 출석 엔티티를 들고, 오늘 날짜로 수령을 기록하는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;      // 이슈 1 그대로

    // (더함) 수령이 기록될 때마다 바뀐 뒤의 출석을 담아 한 번 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // (더함) 오늘 날짜. DateTime.Now.Date를 읽는 유일한 곳이다.
    public DateTime Today { get; }

    // (더함) 지금 출석 상태를 읽기 전용으로 내어 준다.
    public IReadOnlyAttendance Current { get; }

    // 표를 검사해 보상 표를 만들고, (더함) 한 번도 받지 않은 출석 엔티티를 만든다.
    protected override void Awake();

    // 칸 번호(0부터)의 보상을 돌려준다. (이슈 1 그대로)
    public Currency GetReward(int slot);

    // (더함) 오늘 받을 수 있는지 본다.
    public bool CanClaim();

    // (더함) 오늘 기준 칸(0부터)의 표시 상태를 돌려준다.
    public AttendanceSlotState GetSlotState(int slot);

    // (더함) 오늘 날짜로 수령을 기록하고 받은 칸의 보상을 reward에 담는다. 성공하면 OnAttendanceChanged를 한 번 낸다.
    public bool TryClaim(out Currency reward);
}
```

```csharp
// 오늘의 출석 보상 받기(출석 기록 → 재화 지급)를 맡는 유스케이스 클래스.
public class ClaimAttendanceUseCase
{
    // 누르는 순간의 오늘 날짜로 받을 수 있는지 본다.
    public bool CanExecute();

    // 받을 수 있으면 AttendanceManager.TryClaim으로 기록한 뒤 CurrencyManager.Add로 보상을 지급한다.
    public bool Execute();
}
```

```csharp
// 출석 팝업을 열고 닫으며, 칸 7개에 보상과 상태를 그리고 받기 버튼을 처리하는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    // (더함) 받을 수 있을 때의 문구.
    private const string ReadyMessage = "오늘 출석 보상을 받으세요.";

    // (더함) 받을 수 없을 때(받은 뒤)의 문구.
    private const string DoneMessage = "내일 다시 오세요.";

    [SerializeField] private UI_AttendanceSlot[] _slots;           // Slot1~Slot7 순서 (이슈 1 그대로)
    [SerializeField] private Button _closeButton;                  // CloseButton (이슈 1 그대로)
    [SerializeField] private Button _claimButton;                  // (더함) ClaimButton
    [SerializeField] private TextMeshProUGUI _messageText;         // (더함) MessageText

    // (더함) 받기 유스케이스. 팝업이 꺼진 채 시작해 Open이 Start보다 먼저 불리므로 Awake에서 만든다.
    private ClaimAttendanceUseCase _claimUseCase;

    // 필수 칸을 검사하고, 닫기·(더함) 받기 버튼을 연결하고, (더함) 유스케이스를 만든다.
    private void Awake();

    // (더함) OnAttendanceChanged를 구독한다.
    private void Start();

    // (더함) Manager가 남아 있으면 구독을 해제한다.
    private void OnDestroy();

    // 팝업을 켜고 현재 값으로 다시 그린다. (이슈 1 그대로)
    public void Open();

    // 팝업을 끈다. (이슈 1 그대로)
    public void Close();

    // (더함) 출석이 바뀌면 다시 그린다.
    private void OnAttendanceChanged(IReadOnlyAttendance attendance);

    // (더함) 받기 버튼을 누르면 유스케이스로 넘긴다. 다시 그리기는 변경 이벤트가 맡는다.
    private void OnClaimButtonClicked();

    // 칸마다 보상과 (바꿈) Manager.GetSlotState의 상태를 그리고, (더함) ClaimButton 활성과 MessageText를 CanExecute로 맞춘다.
    private void Refresh();
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `LastClaimDate.Date` | `HasValue`가 `false`(없음) | `InvalidOperationException` |
| `Attendance.CanClaim` | 마지막 수령 날짜가 오늘과 같은 날짜 (시각은 따지지 않음) | `false` |
| `Attendance.TryClaim` | `CanClaim(today)`가 `false` (오늘 이미 받음) | `false`를 돌려주고 `slot`은 -1, `ClaimedCount`·`LastClaimDate`는 바꾸지 않음 |
| `Attendance.GetSlotState` | `slot < 0` 또는 `slot >= SlotCount` | `ArgumentOutOfRangeException` |
| `AttendanceManager.TryClaim` | 오늘 받을 수 없음 | `false`, `reward`는 `default(Currency)`, `OnAttendanceChanged`를 내지 않음 |
| `AttendanceManager.GetSlotState` | 칸 번호가 범위 밖 | 엔티티의 `ArgumentOutOfRangeException`을 그대로 올린다 |
| `ClaimAttendanceUseCase.Execute` | `CanExecute()`가 `false` | `false`, 출석 기록과 재화 모두 바꾸지 않음 |
| `ClaimAttendanceUseCase.Execute` | `AttendanceManager.TryClaim`이 `false` | `false`, `CurrencyManager.Add`를 부르지 않음 |
| `UI_AttendancePopup` | `ClaimButton`·`MessageText` 칸이 비어 있음 | `Awake`에서 `Debug.LogError`로 오브젝트와 칸 이름을 알린다 |

### 시그니처를 정하며 결정한 것

- `LastClaimDate`는 `spec.md` §8·`prd.md` ADR-002대로 값 객체로 둔다. 이 이슈에서는 `None`(없음)과 `From(date)`(정상)만 만들고, "깨짐"은 이슈 6에서 더한다. `default(LastClaimDate)`는 `None`이다.
- `Attendance`의 생성자는 이 이슈에서 매개변수 없는 것 하나만 둔다. 받은 총 일수·날짜로 복원하는 생성자(음수 예외 포함)는 이슈 3 완료 조건이므로 이슈 3에서 더한다. 이 이슈의 테스트는 `new Attendance()`와 `TryClaim`으로 상태를 준비한다.
- 완료 조건의 "1일차 칸 번호를 돌려준다"에 맞춰 엔티티는 `TryClaim(DateTime today, out int slot)`로 둔다. 실패하면 `slot`은 -1이다.
- 완료 조건의 "받을 칸은 1일차"를 확인하려고 `NextSlot`(= `ClaimedCount % SlotCount`)을 둔다.
- 다음 날·시계를 되돌림·7일차 반복·7일차 직후 모두 Done은 이슈 3의 완료 조건이다. 이 이슈의 시나리오는 "없음"과 "같은 날"만 다루고, 시그니처는 이슈 3에서 바꾸지 않는다.
- `AttendanceManager`의 읽기 전용 상태 프로퍼티 이름은 타입 이름 `Attendance`와 겹치지 않게 `Current`로 둔다.
- `AttendanceManager`는 `CanClaim()`·`GetSlotState(slot)`에서 `Today`를 엔티티에 넘긴다. 이 이슈에서는 저장하지 않는다 (저장소는 이슈 3).
- `AttendanceSlotState`와 `UI_AttendanceSlot.SetState`는 이슈 1에서 이미 만들었으므로 바꾸지 않는다.
- Manager·UseCase·UI는 MonoBehaviour 싱글톤에 기대므로 EditMode 시나리오로 만들지 않고 「Play로 확인」으로 확인한다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`: `Attendance` (이슈 1의 `SlotCount` 테스트에 더한다)
- `Assets/01_Script/Tests/Editor/Attendance/LastClaimDateTests.cs`: `LastClaimDate`

"오늘"은 2026-12-08을 쓴다. 시각을 따로 적지 않으면 00:00:00이다.

### 정상
- [x] [정상] `Attendance` 생성자 — 새로 만들면 `ClaimedCount`는 0이다
- [x] [정상] `Attendance` 생성자 — 새로 만들면 `LastClaimDate.HasValue`는 `false`다
- [x] [정상] `Attendance.NextSlot` — 한 번도 받지 않았으면 0(1일차)이다
- [x] [정상] `Attendance.CanClaim` — 한 번도 받지 않았으면 오늘 `true`다
- [x] [정상] `Attendance.TryClaim` — 한 번도 받지 않았으면 오늘 받을 때 `true`를 돌려준다
- [x] [정상] `Attendance.TryClaim` — 한 번도 받지 않았으면 오늘 받은 뒤 `ClaimedCount`는 1이다
- [x] [정상] `Attendance.TryClaim` — 한 번도 받지 않았으면 오늘 받은 뒤 `LastClaimDate.Date`는 오늘이다
- [x] [정상] `Attendance.TryClaim` — 한 번도 받지 않았으면 오늘 받을 때 `slot`으로 0(1일차)을 돌려준다
- [x] [정상] `Attendance.NextSlot` — 오늘 1일차를 받았으면 1이다
- [x] [정상] `Attendance.GetSlotState` — 한 번도 받지 않았으면 오늘 칸 0(1일차)은 Ready다
- [x] [정상] `Attendance.GetSlotState` — 오늘 1일차를 받았으면 오늘 칸 0(1일차)은 Done이다
- [x] [정상] `LastClaimDate.None` — `HasValue`는 `false`다
- [x] [정상] `LastClaimDate.From` — 2026-12-08 15:30:00으로 만들면 `HasValue`는 `true`다
- [x] [정상] `LastClaimDate.From` — 2026-12-08 15:30:00으로 만들면 `Date`는 2026-12-08 00:00:00이다
- [x] [정상] `LastClaimDate.Equals` — 같은 날 다른 시각(00:00:01과 23:59:59)으로 만든 두 값은 같다

### 경계
- [x] [경계] `Attendance.GetSlotState` — 한 번도 받지 않았으면 오늘 칸 1~6(2~7일차)은 모두 Wait다
- [x] [경계] `Attendance.GetSlotState` — 오늘 1일차를 받았으면 오늘 칸 1~6(2~7일차)은 모두 Wait다
- [x] [경계] `Attendance.CanClaim` — 오늘 00:00:01에 받았으면 같은 날 23:59:59에 `false`다
- [x] [경계] `Attendance.CanClaim` — 오늘 23:59:59에 받았으면 같은 날 00:00:01에 `false`다
- [x] [경계] `Attendance.TryClaim` — 오늘 23:59:59에 받으면 `LastClaimDate.Date`는 오늘 00:00:00이다
- [x] [경계] `Attendance.GetSlotState` — 칸 번호가 `SlotCount`(7)이면 `ArgumentOutOfRangeException`을 던진다
- [x] [경계] `LastClaimDate` — `default(LastClaimDate)`는 `LastClaimDate.None`과 같다
- [x] [경계] `LastClaimDate.Equals` — 2026-12-08 23:59:59와 2026-12-09 00:00:00으로 만든 두 값은 다르다

### 예외
- [x] [예외] `Attendance.CanClaim` — 오늘 1일차를 받았으면 같은 날 `false`다
- [x] [예외] `Attendance.TryClaim` — 오늘 이미 받았으면 같은 날 다시 받을 때 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — 오늘 이미 받았으면 같은 날 다시 받아도 `ClaimedCount`는 1 그대로다
- [x] [예외] `Attendance.TryClaim` — 오늘 이미 받았으면 같은 날 다시 받아도 `LastClaimDate`는 오늘 그대로다
- [x] [예외] `Attendance.TryClaim` — 오늘 이미 받았으면 같은 날 다시 받을 때 `slot`은 -1이다
- [x] [예외] `Attendance.GetSlotState` — 칸 번호가 -1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `LastClaimDate.Date` — `None`에서 읽으면 `InvalidOperationException`을 던진다

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 한 번도 받지 않은 출석, When 오늘 받을 수 있는지 보면, Then 받을 수 있고 받을 칸은 1일차다. | [정상] `CanClaim` — 한 번도 받지 않았으면 `true` / [정상] `NextSlot` — 한 번도 받지 않았으면 0 |
| Given 한 번도 받지 않은 출석, When 오늘 받으면, Then 성공하고 받은 총 일수는 1, 마지막 수령 날짜는 오늘이 되며, 1일차 칸 번호를 돌려준다. | [정상] `TryClaim` — `true` / `ClaimedCount` 1 / `LastClaimDate.Date` 오늘 / `slot` 0 |
| Given 오늘 이미 받은 출석, When 같은 날 다시 받으면, Then 실패하고 상태가 바뀌지 않는다. | [예외] `TryClaim` — 다시 받으면 `false` / `ClaimedCount` 1 그대로 / `LastClaimDate` 오늘 그대로 / `slot` -1 |
| Given 한 번도 받지 않은 출석, When 오늘의 칸 상태를 보면, Then 1일차는 Ready, 2~7일차는 Wait이다. | [정상] `GetSlotState` — 칸 0 Ready / [경계] `GetSlotState` — 칸 1~6 Wait |
| Given 오늘 1일차를 받은 출석, When 오늘의 칸 상태를 보면, Then 1일차는 Done, 2~7일차는 Wait이다. | [정상] `GetSlotState` — 칸 0 Done / [경계] `GetSlotState` — 칸 1~6 Wait |
| Given 시각이 다른 같은 날짜 두 개 (00:00:01과 23:59:59), When 그 날짜들로 받을 수 있는지 보면, Then 같은 날로 판정한다. | [경계] `CanClaim` — 00:00:01에 받고 23:59:59에 `false` / [경계] `CanClaim` — 23:59:59에 받고 00:00:01에 `false` / [정상] `LastClaimDate.Equals` — 같은 날 다른 시각은 같다 |

완료 조건에 직접 대응하지 않고 더한 시나리오 (완료 조건에 더하자고 제안만 한다, `issues.md`는 고치지 않는다)
- `Attendance` 생성자의 처음 상태 두 개, `NextSlot` — 오늘 1일차를 받았으면 1
- `TryClaim` — 23:59:59에 받아도 날짜만 남는다
- `GetSlotState` — 칸 번호 -1·7이면 `ArgumentOutOfRangeException`
- `LastClaimDate`의 `None`·`From`·`default`·같음/다름, `None`에서 `Date`를 읽으면 `InvalidOperationException`

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play로 확인한다.

- [x] Given 받지 않은 상태의 출석 팝업, When 팝업을 열면, Then 1일차 칸이 Ready로 보이고 `ClaimButton`이 켜져 있으며 `MessageText`는 "오늘 출석 보상을 받으세요."다.
- [x] Given 1일차가 Ready인 팝업, When `ClaimButton`을 누르면, Then 젬이 10 늘어 HUD의 `GemPill`에 반영되고, 1일차 칸이 Done이 되고, 버튼이 꺼지고, `MessageText`가 "내일 다시 오세요."로 바뀐다.
- [x] Given 오늘 받은 뒤 팝업을 닫았다가, When 다시 열면, Then 1일차는 Done이고 버튼은 꺼져 있다.
- [x] Given 받지 않고 팝업을 닫은 상태, When 다시 열면, Then 1일차는 여전히 Ready이고 받을 수 있다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 15 / 경계 8 / 예외 7, 이미 동작 0 |
| Red | OK | 새 테스트 30: 구현 없음 30, 아직 안 함 0, 이미 동작 0 |
| Green | OK | 1번째 시도, 90/90 통과 |
| 화면 연결 | OK | 1바퀴, 스크립트 3 / 에셋 1 |
| Play 확인 | OK | 통과 5, 재현 불가 0 |
| 검증 | OK | EditMode 6/6, Play 5/5 충족 |
| Refactor | OK | Domain 1개 중 1개 (첫 루프), 화면 연결 코드 0개 중 0개, 건너뜀 0 |

시나리오~Refactor(Domain)는 바뀌기 전 루프로 먼저 돌려 커밋했다 (85cce5e). 그 뒤 바뀐 루프로 화면 연결 → Play 확인 → 검증 → Refactor를 이어서 했다.

### 에이전트가 Play로 확인한 것

- [x] Given 받지 않은 상태의 출석 팝업, When 팝업을 열면, Then 1일차 칸이 Ready로 보이고 `ClaimButton`이 켜져 있으며 `MessageText`는 "오늘 출석 보상을 받으세요."다.
  - 본 값: Slot1 Ready(Highlight 활성, Check 비활성), Slot2~7 Wait, ClaimButton.interactable = true, MessageText = "오늘 출석 보상을 받으세요."
  - 화면: Recordings/tdd-auto-loop/attendance-issue-2/1.png (git에 올리지 않음)
- [x] Given 1일차가 Ready인 팝업, When `ClaimButton`을 누르면, Then 젬이 10 늘어 HUD의 `GemPill`에 반영되고, 1일차 칸이 Done이 되고, 버튼이 꺼지고, `MessageText`가 "내일 다시 오세요."로 바뀐다.
  - 본 값: Gem 0 → 10, GemPill "0" → "10", Slot1 Done(Check 활성), ClaimButton.interactable = false, MessageText = "내일 다시 오세요."
  - 화면: Recordings/tdd-auto-loop/attendance-issue-2/2.png (git에 올리지 않음)
- [x] Given 오늘 받은 뒤 팝업을 닫았다가, When 다시 열면, Then 1일차는 Done이고 버튼은 꺼져 있다.
  - 본 값: 다시 연 팝업에서 Slot1 Done, ClaimButton.interactable = false, Gem 10 그대로
  - 화면: Recordings/tdd-auto-loop/attendance-issue-2/3.png (git에 올리지 않음)
- [x] Given 받지 않고 팝업을 닫은 상태, When 다시 열면, Then 1일차는 여전히 Ready이고 받을 수 있다.
  - 본 값: 다시 연 팝업에서 Slot1 Ready, ClaimButton.interactable = true, 이어서 누르니 Gem 0 → 10, Slot1 Done
  - 화면: Recordings/tdd-auto-loop/attendance-issue-2/4.png (git에 올리지 않음)
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.
  - 본 값: Console errors 0, scriptCompilationFailed = false
  - 화면: Recordings/tdd-auto-loop/attendance-issue-2/5.png (git에 올리지 않음)

### 사람이 기기로 볼 것

없음

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [정상] LastClaimDate.Equals(object) — 같은 날짜로 만든 LastClaimDate를 object로 넣으면 true고, null이나 다른 타입이면 false다 (현재 NotImplementedException 스텁)
- [ ] [정상] LastClaimDate.GetHashCode — 같은 날 다른 시각으로 만든 두 값의 해시가 같다 (현재 NotImplementedException 스텁)
- [ ] [정상] LastClaimDate.operator ==, != — 같은 날은 ==이 true고 !=이 false이며, None과 From(날짜)는 서로 다르다 (현재 NotImplementedException 스텁)
- [ ] [경계] LastClaimDate.Equals — None과 From(DateTime.MinValue)는 다르다 (_hasValue 비교 확인)
- [ ] [경계] Attendance.GetSlotState — 칸 번호가 int.MinValue, int.MaxValue이면 ArgumentOutOfRangeException을 던진다
- [ ] [예외] Attendance.TryClaim — 같은 날 실패한 호출 뒤에도 NextSlot은 1이고 GetSlotState(0, 오늘)는 Done이다
- [ ] [경계] Attendance.CanClaim — 어제 받았으면 오늘 true다 (이슈 3 범위. 같은 날 판정이 반대로 짜이지 않았는지 확인)

### 범위 밖에서 찾은 것 (Refactor)

- LastClaimDate의 Equals(object)·GetHashCode·operator ==·operator != 는 아직 NotImplementedException 스텁이다. 구현하면 새 동작이 된다.
- UI_AttendancePopup.Refresh는 _slots·_claimButton·_messageText가 비어 있으면 NullReferenceException을 던진다. Awake는 Debug.LogError만 남기므로, 막으려면 새 null 검사가 필요하다 (새 동작).
- UI_AttendancePopup의 ReadyMessage·DoneMessage 문구가 코드에 const로 있다. 기획 값이 코드에 있음 (1절 시그니처에서 승인된 형태라 그대로 둠).

### Play가 남긴 것

- 되돌린 파일: 없음
- 테스트 계정: autoloop-20261208152529@test.com, autoloop-20261208152640@test.com (Editor PlayerPrefs에 남음)

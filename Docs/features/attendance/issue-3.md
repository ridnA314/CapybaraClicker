# 이슈 3. 출석 진행 저장과 다음 날 이어 받기

- 기준: [issues.md](issues.md) 이슈 3, [prd.md](prd.md), [spec.md](spec.md)
- 앞 이슈: [issue-1.md](issue-1.md), [issue-2.md](issue-2.md)의 승인된 시그니처를 바꾸지 않고 더하기만 한다.

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `IAttendanceRepository` | interface (저장소 약속, 새로 만듦) | `Assets/01_Script/OutGame/Attendance/4.Domain/IAttendanceRepository.cs` |
| `Attendance` | class (엔티티, 복원 생성자를 더하고 `CanClaim`·`GetSlotState`의 규칙을 넓힘) | `Assets/01_Script/OutGame/Attendance/4.Domain/Attendance.cs` |
| `IReadOnlyAttendance` | interface (이슈 2 그대로, 바꾸지 않음) | `Assets/01_Script/OutGame/Attendance/4.Domain/IReadOnlyAttendance.cs` |
| `LastClaimDate` | readonly struct (이슈 2 그대로, 바꾸지 않음) | `Assets/01_Script/OutGame/Attendance/4.Domain/LastClaimDate.cs` |
| `PlayerPrefsAttendanceRepository` | class (저장소 구현, 새로 만듦) | `Assets/01_Script/OutGame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` |
| `AttendanceManager` | MonoBehaviour (`SingletonBehaviour`, 저장소와 복원·저장을 더함) | `Assets/01_Script/OutGame/Attendance/3.Manager/AttendanceManager.cs` |
| `ClaimAttendanceUseCase` | class (이슈 2 그대로, 바꾸지 않음) | `Assets/01_Script/OutGame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` |
| `UI_AttendancePopup`, `UI_AttendanceSlot`, `UI_AttendanceButton` | MonoBehaviour (바꾸지 않음) | `Assets/01_Script/UI/Attendance/` |

### 선언

```csharp
// 받은 총 일수와 마지막 수령 날짜를 읽고 쓰는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
// 불러올 때 값이 없으면 예외 대신 기본값(0, 없음)을 돌려준다. (깨진 값의 처리는 이슈 6에서 더한다)
public interface IAttendanceRepository
{
    // 저장된 받은 총 일수를 돌려준다. 저장된 값이 없으면 0이다.
    int LoadClaimedCount();

    // 저장된 마지막 수령 날짜를 돌려준다. 저장된 값이 없으면 LastClaimDate.None이다.
    LastClaimDate LoadLastClaimDate();

    // 받은 총 일수를 저장한다.
    void SaveClaimedCount(int claimedCount);

    // 마지막 수령 날짜(시각은 버림)를 저장한다.
    void SaveLastClaimDate(DateTime date);
}
```

```csharp
// 받은 총 일수와 마지막 수령 날짜를 들고 수령 규칙을 맡는 출석 엔티티.
public class Attendance : IReadOnlyAttendance
{
    // 한 회차의 칸 수. 프리팹의 Slot1~Slot7과 맞춘 값이다. (이슈 1 그대로)
    public const int SlotCount = 7;

    // 한 번도 받지 않은 출석(받은 총 일수 0, 마지막 수령 날짜 없음)을 만든다. (이슈 2 그대로)
    public Attendance();

    // (더함) 저장된 받은 총 일수와 마지막 수령 날짜로 출석을 복원한다. 받은 총 일수가 음수이면 ArgumentOutOfRangeException을 던진다.
    public Attendance(int claimedCount, LastClaimDate lastClaimDate);

    // 지금까지 받은 총 일수. (이슈 2 그대로)
    public int ClaimedCount { get; private set; }

    // 마지막으로 받은 날짜. (이슈 2 그대로)
    public LastClaimDate LastClaimDate { get; private set; }

    // 다음에 받을 칸 번호(0부터): ClaimedCount % SlotCount. (이슈 2 그대로)
    public int NextSlot { get; }

    // 오늘 날짜로 받을 수 있는지 본다. 날짜는 시각 없이 비교한다.
    // (넓힘) 마지막 수령 날짜가 없거나, 오늘이 마지막 수령 날짜보다 뒤일 때만 true다. 같은 날이거나 앞이면(시계를 되돌림) false다.
    public bool CanClaim(DateTime today);

    // 오늘 날짜로 받는다. 성공하면 받은 칸 번호(0부터)를 slot에 담고 받은 총 일수를 1 늘리고 마지막 수령 날짜를 오늘로 둔다. (이슈 2 그대로)
    public bool TryClaim(DateTime today, out int slot);

    // 오늘 날짜 기준으로 칸(0부터)의 표시 상태를 돌려준다. 이번 회차에서 받은 칸은 Done, 오늘 받을 칸은 Ready, 나머지는 Wait.
    // (넓힘) 오늘 7일차를 받은 직후(ClaimedCount > 0, ClaimedCount % SlotCount == 0, 마지막 수령 날짜가 오늘)에는 모든 칸이 Done이다.
    public AttendanceSlotState GetSlotState(int slot, DateTime today);
}
```

```csharp
// 받은 총 일수와 마지막 수령 날짜를 계정의 이메일별로 PlayerPrefs에 저장하고 읽는 일반 클래스.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 받은 총 일수 키의 뒷부분. 키는 {이메일}_Attendance_ClaimedCount다.
    private const string ClaimedCountKeySuffix = "Attendance_ClaimedCount";

    // 마지막 수령 날짜 키의 뒷부분. 키는 {이메일}_Attendance_LastClaimDate다.
    private const string LastClaimDateKeySuffix = "Attendance_LastClaimDate";

    // 마지막 수령 날짜를 적는 형식. InvariantCulture로 읽고 쓴다.
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙여 계정마다 저장 칸을 나누는 이메일.
    private readonly string _email;

    // 이메일로 저장소를 만든다. 이메일이 비어 있으면 ArgumentException을 던진다.
    public PlayerPrefsAttendanceRepository(string email);

    // 키가 없으면 0, 있으면 저장된 정수를 돌려준다.
    public int LoadClaimedCount();

    // 키가 없으면 None, 있으면 yyyy-MM-dd로 읽은 날짜를 돌려준다.
    public LastClaimDate LoadLastClaimDate();

    // 받은 총 일수를 정수로 저장하고 바로 PlayerPrefs.Save()를 부른다.
    public void SaveClaimedCount(int claimedCount);

    // 날짜를 yyyy-MM-dd(InvariantCulture)로 저장하고 바로 PlayerPrefs.Save()를 부른다.
    public void SaveLastClaimDate(DateTime date);
}
```

```csharp
// 출석 보상 표와 출석 엔티티를 들고, 오늘 날짜로 수령을 기록하고 저장하는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // (더함) 로그인하지 않았을 때 여는 씬 이름.
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;      // 이슈 1 그대로

    // (더함) 받은 총 일수와 마지막 수령 날짜를 저장하고 불러오는 저장소. 만든 뒤에는 약속 타입으로만 든다.
    private IAttendanceRepository _repository;

    // 수령이 기록될 때마다 바뀐 뒤의 출석을 담아 한 번 호출되는 이벤트. (이슈 2 그대로)
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 오늘 날짜. DateTime.Now.Date를 읽는 유일한 곳이다. (이슈 2 그대로)
    public DateTime Today { get; }

    // 지금 출석 상태를 읽기 전용으로 내어 준다. (이슈 2 그대로)
    public IReadOnlyAttendance Current { get; }

    // 표를 검사해 보상 표를 만들고, (바꿈) 로그인한 이메일로 저장소를 만들어 저장된 상태로 출석을 복원한다.
    // 로그인하지 않았으면 경고를 남기고 LoginScene을 열며, 씬이 바뀌기 전 한 프레임 동안 읽을 수 있게 저장소 없이 한 번도 받지 않은 출석을 만든다.
    protected override void Awake();

    // 칸 번호(0부터)의 보상을 돌려준다. (이슈 1 그대로)
    public Currency GetReward(int slot);

    // 오늘 받을 수 있는지 본다. (이슈 2 그대로)
    public bool CanClaim();

    // 오늘 기준 칸(0부터)의 표시 상태를 돌려준다. (이슈 2 그대로)
    public AttendanceSlotState GetSlotState(int slot);

    // 오늘 날짜로 수령을 기록하고 받은 칸의 보상을 reward에 담는다. (더함) 성공하면 마지막 수령 날짜를 먼저, 받은 총 일수를 나중에 저장한 뒤 OnAttendanceChanged를 한 번 낸다.
    public bool TryClaim(out Currency reward);
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance` 복원 생성자 | `claimedCount < 0` | `ArgumentOutOfRangeException` |
| `Attendance.CanClaim` | 마지막 수령 날짜가 오늘과 같은 날짜 (이슈 2 그대로) | `false` |
| `Attendance.CanClaim` | (더함) 오늘이 마지막 수령 날짜보다 앞 (시계를 되돌림) | `false` |
| `Attendance.TryClaim` | `CanClaim(today)`가 `false` (오늘 이미 받음, 시계를 되돌림) | `false`를 돌려주고 `slot`은 -1, `ClaimedCount`·`LastClaimDate`는 바꾸지 않음 |
| `Attendance.GetSlotState` | `slot < 0` 또는 `slot >= SlotCount` (이슈 2 그대로) | `ArgumentOutOfRangeException` |
| `PlayerPrefsAttendanceRepository` 생성자 | 이메일이 `null`이거나 빈 문자열 | `ArgumentException` |
| `PlayerPrefsAttendanceRepository.LoadClaimedCount` | 키가 없음 | 0 |
| `PlayerPrefsAttendanceRepository.LoadLastClaimDate` | 키가 없음 | `LastClaimDate.None` |
| `PlayerPrefsAttendanceRepository.LoadLastClaimDate` | 키는 있는데 `yyyy-MM-dd`로 읽히지 않음 | 예외 없이 `LastClaimDate.None` (이슈 6에서 "깨짐"으로 바꾼다) |
| `AttendanceManager.Awake` | 로그인한 이메일이 없음 | `Debug.LogWarning`을 남기고 `LoginScene`을 연다. 저장소 없이 한 번도 받지 않은 출석을 만든다 |
| `AttendanceManager.Awake` | 저장된 받은 총 일수가 음수 | 복원 생성자의 `ArgumentOutOfRangeException`을 그대로 올린다 (음수를 0으로 보는 처리는 이슈 6의 저장소가 맡는다) |
| `AttendanceManager.TryClaim` | 오늘 받을 수 없음 (이슈 2 그대로) | `false`, `reward`는 `default(Currency)`, 저장하지 않고 `OnAttendanceChanged`를 내지 않음 |

### 시그니처를 정하며 결정한 것

- 이슈 1·2의 승인된 시그니처는 바꾸지 않는다. `Attendance`에는 복원 생성자 하나만 더하고, `CanClaim`·`GetSlotState`는 선언은 그대로 두고 규칙만 넓힌다 (시계를 되돌림, 7일차 직후 모두 Done).
- 복원 생성자는 `issue-2.md`에서 이슈 3으로 미룬 `Attendance(int claimedCount, LastClaimDate lastClaimDate)`다. 음수 일수만 막고, 날짜와 일수의 조합(예: 일수 0인데 날짜 있음)은 막지 않는다. 날짜 → 일수 순서로 저장하다 앱이 꺼지면 이 조합이 생길 수 있고 (`spec.md` §7), 그 상태로도 "그날은 못 받고 다음 날 받는다"가 맞기 때문이다.
- 저장소 약속의 메서드 이름은 `issues.md`·ADR-006의 네 개를 그대로 쓴다. `SaveLastClaimDate`는 "없음"을 저장할 일이 없으므로 `LastClaimDate`가 아니라 `DateTime`을 받는다.
- 저장소의 "깨짐" 처리와 음수 일수를 0으로 보는 처리는 이슈 6의 범위다. 이 이슈의 저장소는 `outgame.md`의 "예외 대신 기본값"만 지켜, 날짜가 읽히지 않으면 `None`을 돌려준다.
- 7일차 직후 모두 Done의 "오늘 받음"은 ADR-002대로 "마지막 수령 날짜가 오늘과 같은 날짜"로 판정한다.
- `AttendanceManager`의 로그인 확인과 `LoginScene` 열기는 `UpgradeManager`·`CurrencyManager`와 같은 모양으로 둔다.
- `PlayerPrefsAttendanceRepository`와 `AttendanceManager`는 PlayerPrefs·MonoBehaviour에 기대므로 EditMode 시나리오로 만들지 않고 「Play로 확인」으로 확인한다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`: `Attendance` (이슈 1·2의 테스트에 더한다)

"오늘"은 2026-12-08, "어제"는 2026-12-07, "내일"은 2026-12-09다. 시각을 따로 적지 않으면 00:00:00이다. "(N, 날짜)"는 복원 생성자 `new Attendance(N, LastClaimDate.From(날짜))`로 만든 출석이다. "어제 1일차를 받았으면"은 `new Attendance()`로 만들고 어제 날짜로 `TryClaim`한 출석이다.

### 정상
- [x] [정상] `Attendance` 복원 생성자 — (3, 어제)로 만들면 `ClaimedCount`는 3이다
- [x] [정상] `Attendance` 복원 생성자 — (3, 어제)로 만들면 `LastClaimDate.Date`는 어제다
- [x] [정상] `Attendance.CanClaim` — 어제 1일차를 받았으면 오늘 `true`다 (이미 동작)
- [x] [정상] `Attendance.NextSlot` — 어제 1일차를 받았으면 1(2일차)이다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — 어제 1일차를 받았으면 오늘 받을 때 `slot`으로 1(2일차)을 돌려준다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — 2026-12-04에 1일차를 받고 사흘 동안 접속하지 않았으면 오늘 받을 때 `slot`으로 1(2일차)을 돌려준다 (이미 동작)
- [x] [정상] `Attendance.GetSlotState` — 어제 1일차를 받았으면 오늘 칸 0(1일차)은 Done이다 (이미 동작)
- [x] [정상] `Attendance.GetSlotState` — 어제 1일차를 받았으면 오늘 칸 1(2일차)은 Ready다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — (7, 어제)이면 오늘 받을 때 `slot`으로 0(1일차)을 돌려준다
- [x] [정상] `Attendance.GetSlotState` — (7, 어제)이면 오늘 칸 0(1일차)은 Ready다

### 경계
- [x] [경계] `Attendance` 복원 생성자 — (0, 없음)으로 만들면 예외 없이 만들어지고 `ClaimedCount`는 0이다
- [x] [경계] `Attendance.CanClaim` — 어제 23:59:59에 받았으면 오늘 00:00:00에 `true`다 (이미 동작)
- [x] [경계] `Attendance.CanClaim` — 내일 00:00:00에 받았으면 오늘 23:59:59에 `false`다
- [x] [경계] `Attendance.TryClaim` — (6, 어제)이면 오늘 받을 때 `slot`으로 6(7일차)을 돌려준다
- [x] [경계] `Attendance.GetSlotState` — (6, 어제)에서 오늘 7일차를 받았으면 오늘 칸 0~6이 모두 Done이다
- [x] [경계] `Attendance.GetSlotState` — (14, 오늘)이면 오늘 칸 0~6이 모두 Done이다
- [x] [경계] `Attendance.GetSlotState` — (0, 오늘)이면 오늘 칸 0~6이 모두 Wait다
- [x] [경계] `Attendance.GetSlotState` — (7, 어제)이면 오늘 칸 1~6(2~7일차)은 모두 Wait다
- [x] [경계] `Attendance.TryClaim` — (7, 어제)이면 오늘 받은 뒤 `ClaimedCount`는 8이다

### 예외
- [x] [예외] `Attendance` 복원 생성자 — 받은 총 일수가 -1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Attendance.CanClaim` — 내일 1일차를 받았으면(시계를 되돌림) 오늘 `false`다
- [x] [예외] `Attendance.TryClaim` — 내일 1일차를 받았으면 오늘 받을 때 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — 내일 1일차를 받았으면 오늘 받아도 `ClaimedCount`는 1 그대로다

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 어제 받은 출석, When 오늘 받을 수 있는지 보면, Then 받을 수 있고 받을 칸은 다음 칸이다. | [정상] `CanClaim` — 어제 1일차를 받았으면 오늘 `true` / [정상] `NextSlot` — 어제 1일차를 받았으면 1 / [경계] `CanClaim` — 어제 23:59:59에 받고 오늘 00:00:00에 `true` |
| Given 1일차를 받고 사흘 동안 접속하지 않은 출석, When 오늘 받으면, Then 2일차를 받는다 (누적형). | [정상] `TryClaim` — 2026-12-04에 받고 오늘 받으면 `slot` 1 |
| Given 받은 총 일수가 7이고 어제 받은 출석, When 오늘 받으면, Then 1일차를 받는다 (반복). | [정상] `TryClaim` — (7, 어제)이면 `slot` 0 / [경계] `TryClaim` — (7, 어제)이면 받은 뒤 `ClaimedCount` 8 |
| Given 오늘 7일차를 받은 출석, When 오늘의 칸 상태를 보면, Then 7칸 모두 Done이다. | [경계] `GetSlotState` — (6, 어제)에서 오늘 7일차를 받으면 칸 0~6 모두 Done / [경계] `GetSlotState` — (14, 오늘)이면 칸 0~6 모두 Done |
| Given 받은 총 일수가 7이고 어제 받은 출석, When 오늘의 칸 상태를 보면, Then 1일차는 Ready, 2~7일차는 Wait이다. | [정상] `GetSlotState` — (7, 어제)이면 칸 0 Ready / [경계] `GetSlotState` — (7, 어제)이면 칸 1~6 Wait |
| Given 마지막 수령 날짜가 내일인 출석 (시계를 되돌림), When 오늘 받을 수 있는지 보면, Then 받을 수 없다. | [예외] `CanClaim` — 내일 1일차를 받았으면 오늘 `false` / [경계] `CanClaim` — 내일 00:00:00에 받고 오늘 23:59:59에 `false` |
| Given 받은 총 일수가 3인 출석, When 그 상태로 복원하면, Then 받은 총 일수는 3이다. | [정상] 복원 생성자 — (3, 어제)이면 `ClaimedCount` 3 |
| Given 받은 총 일수가 음수인 상태, When 출석을 만들려 하면, Then 만들어지지 않는다 (예외). | [예외] 복원 생성자 — -1이면 `ArgumentOutOfRangeException` |

완료 조건에 직접 대응하지 않고 더한 시나리오 (완료 조건에 더하자고 제안만 한다, `issues.md`는 고치지 않는다)
- 복원 생성자 — (3, 어제)이면 `LastClaimDate.Date`는 어제, (0, 없음)이면 예외 없이 `ClaimedCount` 0
- `GetSlotState` — 어제 1일차를 받았으면 칸 0 Done, 칸 1 Ready (Play로 확인의 "2일차가 Ready"를 Domain에서 먼저 확인)
- `TryClaim` — (6, 어제)이면 `slot` 6 (7번째 칸)
- `GetSlotState` — (0, 오늘)이면 모두 Wait (7일차 직후 규칙의 `ClaimedCount > 0` 조건, 날짜만 저장되고 일수 저장 전에 꺼진 상태)
- `TryClaim` — 시계를 되돌렸으면 `false`이고 `ClaimedCount`는 그대로

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play로 확인한다.

- [x] Given 오늘 1일차를 받은 계정, When Play를 멈췄다가 다시 로그인해 팝업을 열면, Then 1일차는 Done이고 버튼은 꺼져 있다.
- [x] Given 1일차를 받은 계정에서 PlayerPrefs의 마지막 수령 날짜를 어제로 고친 상태, When 팝업을 열면, Then 2일차가 Ready이고 받으면 젬이 20 는다.
- [x] Given 받은 총 일수 2, 마지막 수령 날짜 어제로 고친 상태, When 3일차를 받으면, Then 골드가 1,000,000 는다.
- [x] Given 받은 총 일수 7, 마지막 수령 날짜 어제로 고친 상태, When 팝업을 열면, Then 1일차가 Ready다.
- [x] Given 마지막 수령 날짜를 내일로 고친 상태, When 팝업을 열면, Then 버튼이 꺼져 있다.
- [x] Given 계정 A에서 1일차를 받은 뒤, When 계정 B로 로그인해 팝업을 열면, Then 계정 B는 1일차가 Ready다.
- [x] Given 받기를 누른 뒤, When PlayerPrefs를 보면, Then 두 키가 모두 저장되어 있다.
- [x] Given 로그인하지 않고 GameScene에서 바로 Play, When 시작하면, Then 경고가 남고 `LoginScene`이 열린다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 10 / 경계 9 / 예외 4, 이미 동작 7 |
| Red | OK | 새 테스트 23: 구현 없음 12, 아직 안 함 4, 이미 동작 7 |
| Green | OK | 1번째 시도, 113/113 통과 |
| 화면 연결 | OK | 1바퀴, 스크립트 2 / 에셋 0 |
| Play 확인 | OK | 통과 9, 재현 불가 0 (Refactor 뒤 다시 확인도 통과 9) |
| 검증 | OK | EditMode 8/8, Play 9/9 충족 |
| Refactor | OK | 4개 중 4개, 건너뜀 0 |

### 에이전트가 Play로 확인한 것

- [x] Given 오늘 1일차를 받은 계정, When Play를 멈췄다가 다시 로그인해 팝업을 열면, Then 1일차는 Done이고 버튼은 꺼져 있다.
  - 본 값: 다시 로그인한 뒤 ClaimedCount 1, LastClaimDate 2026-12-08, Slot1 Done, Slot2~7 Wait, ClaimButton.interactable = false, MessageText = "내일 다시 오세요."
  - 화면: Recordings/tdd-auto-loop/attendance-issue-3/after-refactor-1.png (git에 올리지 않음)
- [x] Given 1일차를 받은 계정에서 PlayerPrefs의 마지막 수령 날짜를 어제로 고친 상태, When 팝업을 열면, Then 2일차가 Ready이고 받으면 젬이 20 는다.
  - 본 값: Slot2 Ready, ClaimButton 켜짐 → 받은 뒤 젬 10 → 30, ClaimedCount 2, Slot2 Done
  - 화면: Recordings/tdd-auto-loop/attendance-issue-3/after-refactor-2.png (git에 올리지 않음)
- [x] Given 받은 총 일수 2, 마지막 수령 날짜 어제로 고친 상태, When 3일차를 받으면, Then 골드가 1,000,000 는다.
  - 본 값: 받는 순간 골드 59 → 1,000,059 (+1,000,000), GoldPill "1.00M", ClaimedCount 3, Slot3 Done
  - 화면: Recordings/tdd-auto-loop/attendance-issue-3/after-refactor-3.png (git에 올리지 않음)
- [x] Given 받은 총 일수 7, 마지막 수령 날짜 어제로 고친 상태, When 팝업을 열면, Then 1일차가 Ready다.
  - 본 값: Slot1 Ready, Slot2~7 Wait, ClaimButton.interactable = true, MessageText = "오늘 출석 보상을 받으세요."
  - 화면: Recordings/tdd-auto-loop/attendance-issue-3/after-refactor-4.png (git에 올리지 않음)
- [x] Given 마지막 수령 날짜를 내일로 고친 상태, When 팝업을 열면, Then 버튼이 꺼져 있다.
  - 본 값: CanClaim = false, ClaimButton.interactable = false, MessageText = "내일 다시 오세요.", 7칸 모두 Wait
  - 화면: Recordings/tdd-auto-loop/attendance-issue-3/after-refactor-5.png (git에 올리지 않음)
- [x] Given 계정 A에서 1일차를 받은 뒤, When 계정 B로 로그인해 팝업을 열면, Then 계정 B는 1일차가 Ready다.
  - 본 값: 계정 B ClaimedCount 0, Slot1 Ready, ClaimButton 켜짐. 계정 A의 키는 (1, 2026-12-08) 그대로
  - 화면: Recordings/tdd-auto-loop/attendance-issue-3/after-refactor-6.png (git에 올리지 않음)
- [x] Given 받기를 누른 뒤, When PlayerPrefs를 보면, Then 두 키가 모두 저장되어 있다.
  - 본 값: 누르기 전 두 키 없음 → 누른 뒤 `{이메일}_Attendance_ClaimedCount` = 1, `{이메일}_Attendance_LastClaimDate` = "2026-12-08" (레지스트리에도 있음)
  - 화면: Recordings/tdd-auto-loop/attendance-issue-3/after-refactor-7.png (git에 올리지 않음)
- [x] Given 로그인하지 않고 GameScene에서 바로 Play, When 시작하면, Then 경고가 남고 `LoginScene`이 열린다.
  - 본 값: 경고 "로그인한 이메일이 없어 LoginScene을 엽니다." (CurrencyManager·UpgradeManager·AttendanceManager), 활성 씬 LoginScene, 오류 없음
  - 화면: Recordings/tdd-auto-loop/attendance-issue-3/after-refactor-8.png (git에 올리지 않음)
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.
  - 본 값: Console errors 0, scriptCompilationFailed = false
  - 화면: Recordings/tdd-auto-loop/attendance-issue-3/after-refactor-9.png (git에 올리지 않음)

### 사람이 기기로 볼 것

없음

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [경계] Attendance.TryClaim — (6, 어제)에서 오늘 받은 뒤 같은 날 다시 TryClaim하면 false이고 7칸이 계속 Done이다
- [ ] [경계] Attendance.GetSlotState — (7, 오늘)이면 칸 0~6이 모두 Done이고, (7, 어제)로 복원해 내일 기준으로 보면 1일차가 Ready다
- [ ] [경계] Attendance.GetSlotState — (3, 내일)이면 시계를 되돌렸으므로 칸 3은 Ready가 아니라 Wait이다
- [ ] [경계] Attendance 복원 생성자 — (7, 없음)이면 예외 없이 만들어지고 오늘 받을 수 있으며 slot은 0이다
- [ ] [예외] LastClaimDate.Equals(object) — 이 메서드와 GetHashCode, ==, != 연산자는 NotImplementedException을 던진다. 이슈 3에서는 쓰지 않으므로 이후 이슈에서 구현하거나 Attendance가 object 비교를 쓰지 않는지 확인해야 한다

### 범위 밖에서 찾은 것 (Refactor)

- LastClaimDate의 Equals(object)·GetHashCode·operator ==·operator != 가 NotImplementedException 스텁이다. 구현하면 새 동작이 된다.
- AttendanceManager.TryClaim: 로그인하지 않아 _repository가 null인 채 LoginScene으로 넘어가기 전 한 프레임 안에 수령하면 NullReferenceException이 난다. 막으려면 새 검사가 필요하다.
- PlayerPrefsAttendanceRepository.LoadClaimedCount가 음수를 그대로 돌려준다. 음수를 0으로 보는 처리는 이슈 6 범위다 (새 동작).
- PlayerPrefsCurrencyRepository·PlayerPrefsUpgradeRepository의 생성자와 public 메서드에 주석이 빠져 있다. 이번 이슈 밖의 파일이다.

### Play가 남긴 것

- 되돌린 파일: 없음
- 고친 PlayerPrefs: 원래 값으로 되돌림
- 테스트 계정: autoloop-20261208153749@test.com, autoloop-20261208154228@test.com, autoloop-20261208155105@test.com, autoloop-20261208155404@test.com, autoloop-20261208155415@test.com (Editor PlayerPrefs에 남음)

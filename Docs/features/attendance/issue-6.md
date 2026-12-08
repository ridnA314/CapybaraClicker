# 이슈 6. 깨진 출석 데이터 복구

- 기준: [issues.md](issues.md) 이슈 6, [prd.md](prd.md), [spec.md](spec.md)
- 앞 이슈: [issue-1.md](issue-1.md)~[issue-5.md](issue-5.md)의 승인된 시그니처를 바꾸지 않고 더하기만 한다.

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `LastClaimDate` | readonly struct (값 객체, "깨짐" 상태를 더함) | `Assets/01_Script/OutGame/Attendance/4.Domain/LastClaimDate.cs` |
| `Attendance` | class (엔티티, 오늘 날짜로 복원하는 정적 메서드를 더하고 `CanClaim`의 규칙을 넓힘) | `Assets/01_Script/OutGame/Attendance/4.Domain/Attendance.cs` |
| `IAttendanceRepository` | interface (메서드는 그대로, 깨진 값 처리를 주석에 더함) | `Assets/01_Script/OutGame/Attendance/4.Domain/IAttendanceRepository.cs` |
| `PlayerPrefsAttendanceRepository` | class (불러올 때 깨진 값을 처리) | `Assets/01_Script/OutGame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` |
| `AttendanceManager` | MonoBehaviour (복원하면서 날짜를 고쳤으면 바로 저장) | `Assets/01_Script/OutGame/Attendance/3.Manager/AttendanceManager.cs` |

### 선언

```csharp
// (더함) LastClaimDate에 더하는 멤버만 적는다. 나머지는 이슈 2 그대로다.
public readonly struct LastClaimDate : IEquatable<LastClaimDate>
{
    // (더함) 저장된 값이 있는데 읽을 수 없는 "깨짐" 상태. None, 정상과 모두 다르다.
    public static LastClaimDate Broken { get; }

    // (더함) "깨짐" 상태인지. None과 정상에서는 false다.
    public bool IsBroken { get; }

    // (넓힘) 날짜가 있는("정상") 상태인지. "없음"과 "깨짐"에서는 false다.
    public bool HasValue { get; }

    // (넓힘) 마지막 수령 날짜. "없음"이나 "깨짐"에서 읽으면 InvalidOperationException을 던진다.
    public DateTime Date { get; }
}
```

```csharp
// (더함) Attendance에 더하는 멤버만 적는다. 나머지는 이슈 1~3 그대로다.
public class Attendance : IReadOnlyAttendance
{
    // (더함) 오늘 날짜로 출석을 복원한다. 마지막 수령 날짜가 "깨짐"이면 오늘로 고치고 repaired를 true로, 아니면 그대로 두고 false로 돌려준다.
    // 받은 총 일수가 음수이면 ArgumentOutOfRangeException을 던진다. (음수를 0으로 바꾸는 일은 저장소가 한다)
    public static Attendance Restore(int claimedCount, LastClaimDate lastClaimDate, DateTime today, out bool repaired);

    // (넓힘) 마지막 수령 날짜가 "깨짐"이면 오늘 받은 것으로 보아 false다. 나머지 규칙은 이슈 3 그대로다.
    public bool CanClaim(DateTime today);
}
```

```csharp
// (바꿈) 주석만 바뀐다. 불러올 때 값이 없거나 깨졌어도 예외 대신 값을 돌려준다.
public interface IAttendanceRepository
{
    // 받은 총 일수. 키가 없거나 정수로 읽히지 않거나 음수이면 0이다.
    int LoadClaimedCount();

    // 마지막 수령 날짜. 키가 없으면 None, 키는 있는데 yyyy-MM-dd로 읽히지 않으면 Broken이다.
    LastClaimDate LoadLastClaimDate();

    // (이하 이슈 3 그대로) SaveClaimedCount, SaveLastClaimDate
}
```

```csharp
// (바꿈) 몸통만 바뀐다. 시그니처는 이슈 3 그대로다. 어느 경우에도 예외를 던지지 않는다.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 키가 없거나 정수로 읽히지 않거나 음수이면 0, 아니면 저장된 정수를 돌려준다.
    public int LoadClaimedCount();

    // 키가 없으면 None, yyyy-MM-dd로 읽히면 그 날짜, 키는 있는데 읽히지 않으면 Broken을 돌려준다.
    public LastClaimDate LoadLastClaimDate();
}
```

```csharp
// (바꿈) 몸통만 바뀐다. 시그니처는 이슈 5 그대로다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // Awake에서 Attendance.Restore로 복원하고, repaired가 true이면 고친 날짜(오늘)를 SaveLastClaimDate로 바로 저장한다.
    protected override void Awake();
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `LastClaimDate.Date` | `Broken`(깨짐)에서 읽음 | `InvalidOperationException` |
| `Attendance.Restore` | `claimedCount < 0` | `ArgumentOutOfRangeException` |
| `Attendance.CanClaim` | 마지막 수령 날짜가 `Broken` | `false`를 돌려주고 상태를 바꾸지 않음 |
| `PlayerPrefsAttendanceRepository.LoadClaimedCount` | 읽히지 않음·음수 | 예외 없이 0 |
| `PlayerPrefsAttendanceRepository.LoadLastClaimDate` | 키는 있는데 읽히지 않음 | 예외 없이 `Broken` |

### 가정

- 값 객체의 "깨짐"은 `Broken`과 `IsBroken`으로 더하고, 기존 `None`·`From`·`HasValue`·`Date`의 모양은 바꾸지 않는다.
- 복원 생성자 `Attendance(int, LastClaimDate)`는 그대로 둔다. 오늘 날짜로 깨짐을 고치는 길은 새 정적 메서드 `Restore`다.
- 저장소가 음수를 0으로 바꾸므로 `Restore`는 음수를 여전히 예외로 막는다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/LastClaimDateTests.cs`, `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

### 정상
- [x] [정상] `LastClaimDate.Broken` — `IsBroken`은 `true`다
- [x] [정상] `Attendance.Restore` — 깨진 날짜와 오늘 2026-12-08이면 `LastClaimDate.Date`는 2026-12-08이다
- [x] [정상] `Attendance.Restore` — 깨진 날짜이면 `repaired`는 `true`다
- [x] [정상] `Attendance.CanClaim` — 깨진 날짜로 복원한 출석에 오늘을 넣으면 `false`다
- [x] [정상] `Attendance.Restore` — 정상 날짜(어제)이면 `LastClaimDate`는 어제 그대로이고 `repaired`는 `false`다
- [x] [정상] `Attendance.Restore` — 날짜가 없음(`None`)이면 `LastClaimDate`는 `None` 그대로이고 `repaired`는 `false`다

### 경계
- [x] [경계] `Attendance.CanClaim` — 깨진 날짜로 복원한 출석에 오늘 23:59:59를 넣으면 `false`다
- [x] [경계] `Attendance.CanClaim` — 깨진 날짜로 복원한 출석에 내일 00:00:00을 넣으면 `true`다
- [x] [경계] `Attendance.TryClaim` — 받은 총 일수 3에 깨진 날짜로 복원한 출석이 내일 받으면 `slot`은 3(4일차)이다
- [x] [경계] `Attendance.TryClaim` — 받은 총 일수 7에 깨진 날짜로 복원한 출석이 내일 받으면 `slot`은 0(1일차)이다
- [x] [경계] `Attendance.Restore` — 오늘이 2026-12-08 15:30:00이어도 고친 `LastClaimDate.Date`는 2026-12-08 00:00:00이다

### 예외
- [x] [예외] `LastClaimDate.Date` — `Broken`에서 읽으면 `InvalidOperationException`을 던진다
- [x] [예외] `LastClaimDate.Equals` — `Broken`과 `None`은 다르다
- [x] [예외] `Attendance.Restore` — 받은 총 일수가 -1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Attendance.CanClaim` — `Broken`을 직접 넣어 복원 생성자로 만든 출석(받은 총 일수 3)에 오늘을 넣으면 `false`다

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 깨진 마지막 수령 날짜, When 오늘 날짜로 출석을 복원하면, Then 마지막 수령 날짜는 오늘이고 고쳤다고 알려 준다. | [정상] `Restore` 깨진 날짜 → `Date`는 오늘 / [정상] `Restore` → `repaired`는 `true` |
| Given 깨진 날짜로 복원한 출석, When 오늘 받을 수 있는지 보면, Then 받을 수 없다. | [정상] `CanClaim` 오늘 `false` / [경계] 오늘 23:59:59 `false` |
| Given 깨진 날짜로 복원한 출석, When 다음 날 받을 수 있는지 보면, Then 받을 수 있고 받을 칸은 받은 총 일수 기준의 다음 칸이다. | [경계] 내일 00:00:00 `true` / [경계] 3이면 `slot` 3 / [경계] 7이면 `slot` 0 |
| Given 정상이거나 없는 마지막 수령 날짜, When 오늘 날짜로 복원하면, Then 날짜는 그대로이고 고치지 않았다고 알려 준다. | [정상] 정상 날짜 `repaired` `false` / [정상] `None` `repaired` `false` |
| Given 이슈 1~5의 테스트, When EditMode 테스트를 돌리면, Then 모두 통과한다. | 회귀: 기존 테스트 전체 |

대조하며 더한 시나리오: 시각이 낀 오늘(15:30:00)의 날짜 정규화, `Broken`과 `None`의 구별, `Restore`의 음수 예외, 복원 생성자에 `Broken`을 직접 넣은 경우의 `CanClaim`.
완료 조건에 더하자고 제안하는 것: 받은 총 일수가 음수이면 `Restore`가 예외를 던진다(저장소가 0으로 바꿔 넘기는 것이 전제).

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play나 기기 빌드로 확인한다.

- [ ] Given PlayerPrefs의 마지막 수령 날짜를 `abc`로 고친 상태, When 로그인해 GameScene에 들어가면, Then 예외 없이 시작되고, 팝업은 자동으로 열리지 않고, `RedDot`이 꺼져 있고, 팝업을 열어도 버튼이 꺼져 있다.
- [ ] Given 위 상태로 한 번 실행한 뒤, When PlayerPrefs를 보면, Then 마지막 수령 날짜가 오늘 날짜(`yyyy-MM-dd`)로 고쳐져 있다.
- [ ] Given 고쳐진 날짜를 어제로 바꾼 상태, When 팝업을 열면, Then 다음 칸이 Ready이고 받을 수 있다.
- [ ] Given PlayerPrefs의 받은 총 일수를 `-5`로 고친 상태, When 팝업을 열면, Then 예외 없이 1일차 기준으로 보인다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 STOP

- 때: 2026-12-08
- 단계: Play 확인 (1바퀴)
- 이유: 실제 입력으로 버튼을 누를 수 없다 (환경 문제). LoginScene의 ModeLink(540, 764)를 `simulate_pointer`로 `click`과 `down`/`up`으로 눌렀지만 `InputSystemUIInputModule`에 닿지 않아 Title이 '로그인'에서 바뀌지 않았다. 로그인할 수 없어 GameScene에 들어가지 못했다. 이슈 5와 같은 증상이다.
- 끝낸 단계: 시나리오 OK (정상 6 / 경계 5 / 예외 4), Red OK (새 테스트 15, 모두 구현 없음), Green OK (134/134), 화면 연결 OK (스크립트 2)
- Play 확인 결과: 컴파일 오류 없음 1개만 통과. 나머지 4개는 로그인이 안 돼 확인하지 못했다.
- 남은 단계: Play 확인 → 검증 → Refactor → 커밋
- 확인할 것: Green이 남긴 `LastClaimDate`의 `Equals(object)`, `GetHashCode`, `operator ==`, `operator !=`가 아직 `NotImplementedException`이다. 화면 연결 단계는 이것들을 호출하지 않도록 연결했다고 보고했지만 코드를 직접 확인하지는 않았다.
- 커밋: 하지 않음. 바뀐 파일은 작업 트리에 그대로 남아 있다.

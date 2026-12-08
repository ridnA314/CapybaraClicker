# 이슈 4. HUD 알림 점과 입장 시 자동 열기

- 기준: [issues.md](issues.md) 이슈 4, [prd.md](prd.md), [spec.md](spec.md)
- 앞 이슈: [issue-1.md](issue-1.md), [issue-2.md](issue-2.md), [issue-3.md](issue-3.md)의 승인된 시그니처를 바꾸지 않고 더하기만 한다.

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `UI_AttendanceButton` | MonoBehaviour (`RedDot`, 구독, 자동 열기를 더함) | `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` |
| `ClaimAttendanceUseCase` | class (이슈 2 그대로, 바꾸지 않음. `CanExecute()`를 `RedDot`과 자동 열기에 씀) | `Assets/01_Script/OutGame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` |
| `AttendanceManager` | MonoBehaviour (이슈 3 그대로, 바꾸지 않음. `OnAttendanceChanged`를 구독함) | `Assets/01_Script/OutGame/Attendance/3.Manager/AttendanceManager.cs` |
| `UI_AttendancePopup` | MonoBehaviour (이슈 2 그대로, 바꾸지 않음. `Open()`을 자동 열기에 씀) | `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` |
| `Attendance`, `IReadOnlyAttendance`, `LastClaimDate`, `AttendanceSlotState`, `IAttendanceRepository`, `AttendanceRewardTable` 등 | Domain (바꾸지 않음) | `Assets/01_Script/OutGame/Attendance/4.Domain/` |
| (프리팹) | `HUD`의 `AttendanceButton`에 붙은 `UI_AttendanceButton`의 `RedDot` 칸에 자식 `RedDot`을 연결 | `Assets/02_Prefab/UI/HUD.prefab` |

### 선언

```csharp
// HUD의 출석 버튼을 누르면 출석 팝업을 열고, 오늘 받을 수 있으면 RedDot을 켜고 GameScene에 들어올 때 팝업을 한 번 자동으로 여는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;                // AttendanceButton (이슈 1 그대로)
    [SerializeField] private UI_AttendancePopup _popup;     // ---UI--- 아래의 꺼 둔 팝업 (이슈 1 그대로)
    [SerializeField] private GameObject _redDot;            // (더함) AttendanceButton의 자식 RedDot

    // (더함) 받을 수 있는지 묻는 받기 유스케이스. RedDot과 자동 열기에 쓴다.
    private ClaimAttendanceUseCase _claimUseCase;

    // 필수 칸(Button, Popup, (더함) RedDot)을 검사하고, (더함) 유스케이스를 만든다.
    private void Awake();

    // 버튼을 연결하고, (더함) OnAttendanceChanged를 구독하고, 현재 값으로 RedDot을 맞추고, 받을 수 있으면 팝업을 한 번 연다.
    private void Start();

    // (더함) Manager가 남아 있으면 OnAttendanceChanged 구독을 해제한다.
    private void OnDestroy();

    // 버튼을 누르면 팝업을 연다. (이슈 1 그대로)
    private void OnButtonClicked();

    // (더함) 출석이 바뀌면 RedDot을 다시 맞춘다.
    private void OnAttendanceChanged(IReadOnlyAttendance attendance);

    // (더함) ClaimAttendanceUseCase.CanExecute()가 true일 때만 RedDot을 켠다.
    private void RefreshRedDot();
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `UI_AttendanceButton.Awake` | `Button`·`Popup`·`RedDot` 칸 중 비어 있는 것이 있음 | `Debug.LogError`로 오브젝트와 칸 이름을 알린다 (이슈 1의 UI 규칙 그대로) |
| `UI_AttendanceButton.Start` | 오늘 받을 수 없음 (`CanExecute()`가 `false`: 오늘 이미 받음, 시계를 되돌림) | 팝업을 열지 않고 `RedDot`을 끈다 |
| `UI_AttendanceButton.OnDestroy` | `AttendanceManager.Instance`가 이미 `null` | 해제하지 않고 끝낸다 (예외 없음) |
| `UI_AttendanceButton.OnAttendanceChanged` | 받은 뒤 이벤트가 옴 | `CanExecute()`가 `false`이므로 `RedDot`을 끈다 |

### 시그니처를 정하며 결정한 것

- 이슈 1~3의 승인된 시그니처는 바꾸지 않는다. `UI_AttendanceButton`에 칸 하나(`_redDot`), 필드 하나(`_claimUseCase`), Unity 메서드 `OnDestroy`, private 메서드 둘(`OnAttendanceChanged`, `RefreshRedDot`)만 더한다. Domain·UseCase·Manager·Popup은 그대로 쓴다.
- `RedDot`은 `HUD.prefab`에서 `AttendanceButton`의 자식 GameObject이므로 `GameObject` 칸으로 받고 `SetActive`로 켜고 끈다.
- `RedDot`과 자동 열기는 `issues.md`대로 `ClaimAttendanceUseCase.CanExecute()`로 정한다. `outgame.md`의 "버튼의 활성 여부는 UseCase의 `CanExecute`로 정한다"와 같은 모양이다. 이벤트 인자 `IReadOnlyAttendance`는 쓰지 않고 `UI_AttendancePopup`과 같이 다시 묻는다.
- 유스케이스는 `UI_AttendancePopup`과 같이 `Awake`에서 만든다. `Start`보다 먼저 있어야 자동 열기 판정에 쓸 수 있다.
- 자동 열기는 `prd.md` ADR-008대로 `Start`에서 한 번만 한다. 이벤트를 받을 때는 `RedDot`만 갱신하고 팝업은 열지 않는다 (이슈 5의 앱 복귀도 같은 경로를 쓴다).
- 꺼 둔 팝업은 `Open()`의 `SetActive(true)`에서 `Awake`가 먼저 불리므로, 다른 오브젝트의 `Start`에서 `Open()`을 불러도 팝업의 유스케이스가 준비되어 있다 (issue-2.md의 결정 그대로).
- 로그인하지 않은 경우는 이슈 3대로 `AttendanceManager`가 `LoginScene`을 열고 한 프레임 동안 한 번도 받지 않은 출석을 내어 준다. 이 한 프레임에 팝업이 자동으로 열릴 수 있으나 씬이 바로 바뀌므로 따로 막지 않는다.
- `UI_AttendanceButton`은 MonoBehaviour와 싱글톤에 기대므로 EditMode 시나리오로 만들지 않고 「Play로 확인」으로 확인한다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일: 새로 만들지 않는다. 기존 `Assets/01_Script/Tests/Editor/` 전체(출석은 `Attendance/AttendanceTests.cs`, `Attendance/AttendanceRewardTableTests.cs`, `Attendance/LastClaimDateTests.cs`)를 회귀로 돌린다.

이 이슈의 시그니처에는 EditMode로 확인할 새 public 동작(Domain 타입, 순수 C# 함수)이 없다. `RedDot`과 자동 열기가 기대는 판정은 `Attendance.CanClaim`이며, 쓰이는 상태(한 번도 받지 않음 → `true`, 오늘 받음 → `false`, 어제 받음 → `true`, 시계를 되돌림 → `false`)는 issue-2.md·issue-3.md의 승인된 시나리오와 테스트가 이미 확인한다. 같은 테스트를 다시 만들지 않으려고 새 시나리오는 두지 않는다.

### 정상
- 없음

### 경계
- 없음

### 예외
- 없음

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| 이 이슈에서는 Domain이 바뀌지 않는다. Given 이슈 1~3의 테스트, When EditMode 테스트를 돌리면, Then 모두 통과한다. | 회귀: 기존 테스트 전체 |

완료 조건에 직접 대응하지 않고 더한 시나리오: 없음.

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play로 확인한다.

- [x] Given 오늘 받지 않은 계정, When 로그인해 GameScene에 들어가면, Then 출석 팝업이 자동으로 한 번 열리고 HUD의 `RedDot`이 켜져 있다.
- [x] Given 오늘 이미 받은 계정, When 로그인해 GameScene에 들어가면, Then 팝업이 열리지 않고 `RedDot`이 꺼져 있다.
- [x] Given 자동으로 열린 팝업, When `ClaimButton`을 누르면, Then `RedDot`이 바로 꺼진다.
- [x] Given 자동으로 열린 팝업을 받지 않고 닫은 상태, When HUD를 보면, Then `RedDot`이 켜져 있고 버튼으로 다시 열어 받을 수 있다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 새 시나리오 0 (EditMode 완료 조건은 회귀 확인 1개뿐이라 EditMode 0개로 처리) |
| Red | 건너뜀 | EditMode 완료 조건 없음 |
| Green | 건너뜀 | EditMode 완료 조건 없음 |
| 화면 연결 | OK | 1바퀴, 스크립트 1 / 에셋 1 |
| Play 확인 | OK | 통과 5, 재현 불가 0 |
| 검증 | OK | EditMode 1/1 (회귀 113/113), Play 5/5 충족 |
| Refactor | OK | 0개 중 0개, 건너뜀 0 |

### 에이전트가 Play로 확인한 것

- [x] Given 오늘 받지 않은 계정, When 로그인해 GameScene에 들어가면, Then 출석 팝업이 자동으로 한 번 열리고 HUD의 `RedDot`이 켜져 있다.
  - 본 값: 진입 직후 팝업 활성, ClaimButton 켜짐, RedDot 켜짐. 닫은 뒤 저절로 다시 열리지 않음
  - 화면: Recordings/tdd-auto-loop/attendance-issue-4/1.png (git에 올리지 않음)
- [x] Given 오늘 이미 받은 계정, When 로그인해 GameScene에 들어가면, Then 팝업이 열리지 않고 `RedDot`이 꺼져 있다.
  - 본 값: 팝업 비활성, RedDot 꺼짐
  - 화면: Recordings/tdd-auto-loop/attendance-issue-4/2.png (git에 올리지 않음)
- [x] Given 자동으로 열린 팝업, When `ClaimButton`을 누르면, Then `RedDot`이 바로 꺼진다.
  - 본 값: 클릭 전 RedDot 켜짐 → 클릭 직후 꺼짐, ClaimButton 꺼짐, MessageText "내일 다시 오세요."
  - 화면: Recordings/tdd-auto-loop/attendance-issue-4/3.png (git에 올리지 않음)
- [x] Given 자동으로 열린 팝업을 받지 않고 닫은 상태, When HUD를 보면, Then `RedDot`이 켜져 있고 버튼으로 다시 열어 받을 수 있다.
  - 본 값: 닫은 뒤 RedDot 켜짐, AttendanceButton으로 다시 열면 ClaimButton 켜짐
  - 화면: Recordings/tdd-auto-loop/attendance-issue-4/4.png (git에 올리지 않음)
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.
  - 본 값: 컴파일 오류·예외 없음 (Editor.log 검색)
  - 화면: Recordings/tdd-auto-loop/attendance-issue-4/1.png (git에 올리지 않음)

### 사람이 기기로 볼 것

없음

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [Play] UI_AttendanceButton — 로그인하지 않고 GameScene에 직접 들어가면 AttendanceManager가 LoginScene으로 넘기고 Console에 NullReferenceException이 없다
- [ ] [Play] UI_AttendanceButton — 팝업을 연 채 GameScene을 나가거나 Play를 멈출 때 OnDestroy에서 예외가 없다 (Manager가 먼저 사라진 순서)
- [ ] [Play] UI_AttendanceButton — 받은 뒤 팝업을 닫고 AttendanceButton을 다시 눌러도 ClaimButton이 꺼진 채이고 RedDot이 켜지지 않는다
- [ ] [Play] UI_AttendanceButton — 자동으로 열린 팝업을 닫은 뒤 이벤트가 와도 팝업이 다시 저절로 열리지 않는다

### 범위 밖에서 찾은 것 (Refactor)

없음

### Play가 남긴 것

- 되돌린 파일: 없음
- 테스트 계정: autoloop-20261208160234@test.com, autoloop-20261208160545@test.com (Editor PlayerPrefs에 남음)

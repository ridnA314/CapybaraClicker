# 이슈 5. 앱 복귀 시 날짜 다시 확인

- 기준: [issues.md](issues.md) 이슈 5, [prd.md](prd.md), [spec.md](spec.md)
- 앞 이슈: [issue-1.md](issue-1.md)~[issue-4.md](issue-4.md)의 승인된 시그니처를 바꾸지 않고 더하기만 한다.

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `AttendanceManager` | MonoBehaviour (`OnApplicationPause`와 지난번 판정을 든 칸을 더함) | `Assets/01_Script/OutGame/Attendance/3.Manager/AttendanceManager.cs` |
| `UI_AttendanceButton` | MonoBehaviour (이슈 4 그대로, 바꾸지 않음. 이미 `OnAttendanceChanged`로 `RedDot`을 맞춘다) | `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` |
| `Attendance`, `IReadOnlyAttendance`, `LastClaimDate`, `AttendanceSlotState`, `IAttendanceRepository`, `AttendanceRewardTable` 등 | Domain (바꾸지 않음) | `Assets/01_Script/OutGame/Attendance/4.Domain/` |
| `ClaimAttendanceUseCase`, `UI_AttendancePopup`, `UI_AttendanceSlot` | (바꾸지 않음) | 이슈 2·4 그대로 |

### 선언

```csharp
// (더함) AttendanceManager에 더하는 멤버만 적는다. 나머지는 이슈 1~3 그대로다.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // (더함) 마지막으로 계산해 둔 "오늘 받을 수 있는지". 앱 복귀 때 다시 계산한 값과 비교해 달라졌는지 본다.
    private bool _canClaim;

    // (더함) 앱이 백그라운드에서 돌아오면(pause가 false) 오늘 날짜로 받을 수 있는지 다시 계산한다.
    // 이전 판정과 달라졌을 때만 OnAttendanceChanged를 한 번 낸다. 백그라운드로 갈 때(pause가 true)는 아무것도 하지 않는다.
    private void OnApplicationPause(bool pause);
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `AttendanceManager.OnApplicationPause` | `pause`가 `true` (백그라운드로 감) | 아무것도 하지 않는다 |
| `AttendanceManager.OnApplicationPause` | 복귀했는데 판정이 이전과 같음 (날짜가 안 바뀜) | 이벤트를 내지 않는다 |
| `AttendanceManager.OnApplicationPause` | 로그인하지 않아 저장소 없이 만든 출석 | 판정만 다시 계산하고 예외 없이 끝낸다 |
| `AttendanceManager.OnApplicationPause` | 복귀했는데 판정이 `false`에서 `true`로 바뀜 (자정이 지남) | `_canClaim`을 갱신하고 `OnAttendanceChanged`를 한 번 낸다. 팝업은 열지 않는다 |

### 시그니처를 정하며 결정한 것

- 이슈 1~4의 승인된 시그니처는 바꾸지 않는다. `AttendanceManager`에 칸 하나(`_canClaim`)와 Unity 메서드 `OnApplicationPause` 하나만 더한다. Domain·UseCase·UI는 바뀌지 않는다.
- "이전과 달라졌을 때만 낸다"는 비교 기준이 필요해서 지난번 판정을 `_canClaim`에 든다. `Awake`가 복원을 마친 뒤 한 번 계산해 두고, `TryClaim`이 성공해 이벤트를 낼 때도 같은 값으로 갱신한다(안 하면 받은 뒤 복귀할 때 헛 이벤트가 난다). 이 두 갱신은 기존 메서드의 몸통에 한 줄씩 더하는 구현 세부이며 시그니처는 그대로다.
- 날짜가 바뀌어도 `CanClaim`이 `true`로 그대로면(예: 안 받은 채 하루가 지남) 이벤트를 내지 않는다. 이슈의 말대로 "받을 수 있는지가 바뀌었을 때"만 낸다.
- Manager는 UI를 모르므로 `OnApplicationPause`는 이벤트만 낸다. `RedDot` 갱신은 이슈 4의 `UI_AttendanceButton.OnAttendanceChanged`가 맡는다. 팝업은 자동으로 열지 않는다(ADR-008).
- 판정 규칙(날짜만 바뀌면 판정이 바뀐다)은 Domain `Attendance.CanClaim(DateTime today)`에 이미 있다. 오늘 날짜는 인자로 받으므로 같은 엔티티에 날짜만 바꿔 넣어 EditMode로 확인할 수 있다.
- `issues.md` 이슈 5의 EditMode 완료 조건은 둘이다. ①(같은 엔티티가 넣어 준 날짜만으로 판정이 바뀐다)은 새 시나리오를 뽑고, ②(이슈 1~4 테스트 회귀)는 새 시나리오를 만들지 않는 회귀 확인이다. 그래서 `editmode_criteria`에는 새 시나리오를 뽑는 조건 수인 ①만 센다(1).
- `OnApplicationPause`는 MonoBehaviour와 Unity 이벤트에 기대므로 EditMode 시나리오로 만들지 않고 「Play로 확인」에 둔다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (기존 파일에 더한다). 이슈 1~4 테스트 전체는 회귀로 돌린다.

### 정상
- [x] [정상] Attendance.CanClaim — 복원 생성자로 (1, 어제)를 만들고 어제 날짜를 넣으면 false다 (이미 동작)
- [x] [정상] Attendance.CanClaim — 복원 생성자로 (1, 어제)를 만들고 오늘 날짜를 넣으면 true다 (이미 동작)
- [x] [정상] Attendance.CanClaim — 같은 엔티티 (1, 어제)에 어제 날짜를 먼저 넣어 false를 얻은 뒤 오늘 날짜를 넣으면 true다 (이미 동작)

### 경계
- [x] [경계] Attendance.CanClaim — 같은 엔티티 (1, 어제)에 오늘 날짜를 먼저 넣어 true를 얻은 뒤 어제 날짜를 넣어도 false다. 묻는 순서와 상관없다 (이미 동작)
- [x] [경계] Attendance.CanClaim — (1, 어제)에 어제 23시 59분 59초를 넣으면 false이고 오늘 0시 0분 0초를 넣으면 true다. 시각이 아니라 날짜로만 바뀐다 (이미 동작)

### 예외
- [x] [예외] Attendance.CanClaim — 어제 날짜를 넣어 false를 얻은 뒤에도 ClaimedCount는 1, LastClaimDate.Date는 어제 그대로다. 묻는 것은 상태를 바꾸지 않는다 (이미 동작)

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 어제 받은 출석, When 어제 날짜와 오늘 날짜로 각각 받을 수 있는지 보면, Then 어제는 받을 수 없고 오늘은 받을 수 있다 (같은 엔티티, 날짜만 다름) | [정상] 어제 날짜 false / [정상] 오늘 날짜 true / [정상] 같은 엔티티 어제 false 뒤 오늘 true / [경계] 묻는 순서 무관 / [경계] 23:59:59와 0:00:00 / [예외] 묻기만 해서는 상태가 바뀌지 않음 |
| Given 이슈 1~4의 테스트, When EditMode 테스트를 돌리면, Then 모두 통과한다 | 회귀: 기존 테스트 전체 |

완료 조건에 직접 대응하지 않고 더한 시나리오: [경계] 묻는 순서 무관, [경계] 23:59:59와 0:00:00, [예외] 묻기만 해서는 상태가 바뀌지 않음 (모두 ①의 "날짜만으로 판정이 바뀐다"를 좁혀 확인한다).

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play나 기기 빌드로 확인한다. (Editor에서는 백그라운드 전환을 그대로 재현하기 어렵다. 기기 빌드에서 확인한다)

- [ ] Given 오늘 받은 뒤 `RedDot`이 꺼진 상태로 앱을 백그라운드로 보내고 자정이 지남, When 앱으로 돌아오면, Then `RedDot`이 켜지고 팝업은 열리지 않는다.
- [ ] Given 날짜가 바뀌지 않은 채 백그라운드에 갔다 옴, When 앱으로 돌아오면, Then `RedDot`과 화면이 그대로다.
- [ ] Given 23:59에 팝업을 연 채 자정이 지남, When 팝업을 닫았다가 다시 열면, Then 다음 칸이 Ready이고 받을 수 있다.
- [ ] Given 23:59에 받을 수 있는 상태로 팝업을 열고 00:00이 지난 뒤, When `ClaimButton`을 누르면, Then 누른 순간의 날짜로 기록된다.
- [ ] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 STOP

- 때: 2026-12-08
- 단계: Play 확인 (여섯 번째 시도, Unity CLI 1.3.0 업데이트 뒤)
- 이유: 실제 입력으로 버튼을 누를 수 없다 (환경 문제). Unity CLI는 1.3.0으로 올랐지만 이 세션의 MCP 서버는 옛 버전으로 붙어 있어 도구와 인자가 그대로다 (입력 주입은 `simulate_pointer(x, y, action, button)` 하나, CLI의 `unity command runtime simulate_pointer`도 같은 명령). 이번에는 `Pointer.current.position`이 (1425.5, 1252.05) → (540, 764)로 반영됐지만, ModeLink (RectTransform 중심 (540.5, 763.75), ScreenSpaceOverlay, 1080x2400) 클릭이 `InputSystemUIInputModule`에 닿지 않아 화면이 바뀌지 않았다. `click`, 그리고 `move`·`down`·`up` 순서 입력 모두 같았다.
- 끝낸 단계: 시나리오 OK (정상 3 / 경계 2 / 예외 1, 이미 동작 6), Red OK (새 테스트 6, 모두 이미 동작), Green OK (119/119), 화면 연결 OK (스크립트 1)
- 남은 단계: Play 확인 → 검증 → Refactor → 커밋
- 다시 하려면: Claude Code 세션을 새로 시작해 MCP 서버를 1.3.0으로 다시 붙인 뒤 재시도한다. 1·2번(백그라운드 복귀)은 기기 빌드에서 사람이 확인한다.
- 일곱 번째 시도 (2026-12-08, 새 세션, Unity CLI 1.3.0): 컴파일 오류 0개 확인. Play 진입 후 LoginScene의 ModeLink (540, 764)를 `click`했으나 화면이 그대로다. 같은 증상이라 입력 주입은 여전히 UI에 닿지 않는다. Play 확인 항목은 모두 미완료로 남긴다.
- 커밋: 하지 않음. 바뀐 파일은 작업 트리에 그대로 남아 있다. (`Assets/06_Font/*.asset` 2개는 이 이슈의 변경이 아니므로 커밋 대상이 아니다.)

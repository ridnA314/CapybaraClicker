# 출석체크 이슈 분해

- 기준 문서: [prd.md](prd.md), [spec.md](spec.md)
- 수직 슬라이싱 원칙으로 나눴다. 각 이슈는 UI부터 Domain·저장까지 필요한 계층을 함께 만들어, 이슈 하나만 끝내도 화면에서 보여 줄 수 있는 동작이 생긴다.
- 이슈는 앞 이슈의 결과를 쓰는 순서로 놓았다. 위에서부터 차례로 진행한다.
- 완료 조건은 Given-When-Then 형식이며 두 종류로 나눈다.
  - **EditMode 테스트**: `Assets/01_Script/Tests/Editor/Attendance/`의 테스트로 확인한다. `4.Domain`을 고친 뒤에는 EditMode 테스트가 모두 통과해야 끝난 것이다.
  - **Play로 확인**: EditMode 테스트로 확인할 수 없어서 Unity Editor의 Play나 기기 빌드로 확인한다.
- 날짜가 바뀐 상황은 PC 시계를 바꾸는 대신, Editor의 PlayerPrefs(레지스트리 `HKCU\Software\Unity\UnityEditor\DefaultCompany\CapybaraClicker`)에 있는 `{이메일}_Attendance_LastClaimDate` 값을 고쳐서 만든다.

## 진행 순서

| # | 이슈 | 보여 줄 수 있는 동작 | 앞 이슈에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 출석 팝업 열기·닫기와 보상 표 표시 | HUD 버튼으로 팝업을 열고 7칸 보상을 본다 | - |
| 2 | 오늘의 출석 보상 받기 | 버튼을 눌러 보상을 받고 칸이 Done이 된다 | 1의 팝업, 보상 표, `AttendanceManager` |
| 3 | 출석 진행 저장과 다음 날 이어 받기 | 다시 실행해도 진행이 남고, 다음 날 다음 칸을 받는다 | 2의 `Attendance`, 수령 흐름 |
| 4 | HUD 알림 점과 입장 시 자동 열기 | 받을 게 있으면 `RedDot`이 켜지고 팝업이 자동으로 열린다 | 3의 저장된 상태와 `CanClaim` |
| 5 | 앱 복귀 시 날짜 다시 확인 | 백그라운드에서 돌아왔을 때 날이 바뀌었으면 `RedDot`이 켜진다 | 4의 `RedDot`, `OnAttendanceChanged` |
| 6 | 깨진 출석 데이터 복구 | 저장 값이 깨져도 그날은 막히고 다음 날 정상으로 받는다 | 3의 저장소와 복원 흐름 |

---

## 이슈 1. 출석 팝업 열기·닫기와 보상 표 표시

### 설명
HUD의 `AttendanceButton`을 누르면 출석 팝업이 열리고, 7칸에 보상 표의 일차와 보상이 보인다. 이 이슈에서는 아직 받을 수 없으며, 모든 칸이 Wait 상태로 보인다.

**만드는 것**
- **Domain**
  - `AttendanceRewardTableSO`: 칸마다 `CurrencyType`과 수량을 든다.
  - `Attendance.SlotCount`(= 7) 상수를 둔다.
  - 표를 검사하는 함수를 둔다. 빠지거나 잘못된 항목을 모아서 돌려준다.
- **Data**: `Assets/07_Data/AttendanceRewardTable.asset`을 만들고 아래 값을 넣는다.
  - 젬 10 / 젬 20 / 골드 1,000,000 / 젬 50 / 젬 100 / 젬 500 / 젬 1,000
- **Manager**: `AttendanceManager`
  - `SingletonBehaviour`를 상속하고 GameScene의 `---Manager---` 아래에 둔다.
  - 시작할 때 표를 검사하고, 잘못됐으면 예외로 알린다.
  - `GetReward(slot)`로 칸의 보상을 내어 준다.
- **UI**
  - `UI_AttendancePopup`: 칸 7개를 그리고 `CloseButton`으로 닫는다.
  - `UI_AttendanceSlot`: `Day` 텍스트, `Amount` 텍스트, 재화 종류별 `Coin` 아이콘(`UI_ic_gold`, `UI_ic_gem`)을 그린다.
  - `UI_AttendanceButton`: HUD 버튼을 누르면 팝업을 연다.
- **씬·프리팹**: `UI_AttendancePopup`을 GameScene의 `---UI---` 아래에 꺼 둔 상태로 두고, 위 스크립트들을 연결한다.

### 완료 조건

**EditMode 테스트**
- Given 7칸이 모두 올바른 보상 표, When 표를 검사하면, Then 잘못된 항목이 없다.
- Given 칸이 6개인 보상 표, When 표를 검사하면, Then 칸 수가 `SlotCount`와 다르다고 알린다.
- Given 수량이 0인 칸이 있는 보상 표, When 표를 검사하면, Then 그 칸의 수량이 잘못됐다고 알린다.
- Given 정의되지 않은 재화 종류가 있는 보상 표, When 표를 검사하면, Then 그 칸의 재화 종류가 잘못됐다고 알린다.
- Given 칸 수와 수량이 함께 잘못된 보상 표, When 표를 검사하면, Then 잘못된 항목을 모두 함께 알린다.

**Play로 확인**
- Given 로그인한 뒤 GameScene, When HUD의 `AttendanceButton`을 누르면, Then 출석 팝업이 열린다.
- Given 열린 출석 팝업, When 화면을 보면, Then 7칸에 "1일차"~"7일차"와 보상 표의 재화 아이콘·수량이 보인다. 3일차는 골드 아이콘에 1,000,000, 나머지는 젬 아이콘이다.
- Given 열린 출석 팝업, When `CloseButton`을 누르면, Then 팝업이 닫힌다.
- Given `AttendanceManager`에 보상 표가 연결되지 않은 GameScene, When Play를 누르면, Then Console에 무엇이 잘못됐는지 적힌 예외가 남는다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 이슈 2. 오늘의 출석 보상 받기

### 설명
팝업에서 오늘 칸이 Ready로 보이고, `ClaimButton`을 누르면 그 칸의 보상이 재화에 더해진다. 받은 칸은 Done이 되고 버튼이 꺼진다. 이 이슈에서는 아직 저장하지 않으므로, 다시 실행하면 처음 상태로 돌아간다.

**만드는 것**
- **Domain**
  - `Attendance` 엔티티와 `IReadOnlyAttendance`를 만든다.
    - 상태: `ClaimedCount`와 `LastClaimDate`(이 이슈에서는 "없음/정상" 두 상태만 쓴다).
    - 규칙: `CanClaim(today)`, `TryClaim(today)`, `GetSlotState(slot, today)`.
  - `AttendanceSlotState`(Done/Ready/Wait)를 만든다.
- **Manager**: `AttendanceManager`
  - 엔티티를 든다.
  - `DateTime.Now.Date`를 읽는 곳은 `Today` 한 곳뿐이다.
  - `TryClaim(out Currency reward)`로 기록하고 `OnAttendanceChanged`를 낸다.
- **UseCase**: `ClaimAttendanceUseCase`
  - `CanExecute`: 누르는 순간의 날짜로 받을 수 있는지 검사한다.
  - `Execute`: 출석 기록 → `CurrencyManager.Add` 순서로 처리한다.
- **UI**
  - `UI_AttendancePopup`: 열 때와 `OnAttendanceChanged`를 받을 때 칸 상태, `ClaimButton` 활성, `MessageText`를 다시 그린다.
  - `UI_AttendanceSlot`: 상태에 맞게 `ReadyBg`, `Highlight`, `Sparkle`, `DoneCover`, `Check`를 켜고 끈다.

### 완료 조건

**EditMode 테스트**
- Given 한 번도 받지 않은 출석, When 오늘 받을 수 있는지 보면, Then 받을 수 있고 받을 칸은 1일차다.
- Given 한 번도 받지 않은 출석, When 오늘 받으면, Then 성공하고 받은 총 일수는 1, 마지막 수령 날짜는 오늘이 되며, 1일차 칸 번호를 돌려준다.
- Given 오늘 이미 받은 출석, When 같은 날 다시 받으면, Then 실패하고 상태가 바뀌지 않는다.
- Given 한 번도 받지 않은 출석, When 오늘의 칸 상태를 보면, Then 1일차는 Ready, 2~7일차는 Wait이다.
- Given 오늘 1일차를 받은 출석, When 오늘의 칸 상태를 보면, Then 1일차는 Done, 2~7일차는 Wait이다.
- Given 시각이 다른 같은 날짜 두 개 (00:00:01과 23:59:59), When 그 날짜들로 받을 수 있는지 보면, Then 같은 날로 판정한다.

**Play로 확인**
- Given 받지 않은 상태의 출석 팝업, When 팝업을 열면, Then 1일차 칸이 Ready로 보이고 `ClaimButton`이 켜져 있으며 `MessageText`는 "오늘 출석 보상을 받으세요."다.
- Given 1일차가 Ready인 팝업, When `ClaimButton`을 누르면, Then 젬이 10 늘어 HUD의 `GemPill`에 반영되고, 1일차 칸이 Done이 되고, 버튼이 꺼지고, `MessageText`가 "내일 다시 오세요."로 바뀐다.
- Given 오늘 받은 뒤 팝업을 닫았다가, When 다시 열면, Then 1일차는 Done이고 버튼은 꺼져 있다.
- Given 받지 않고 팝업을 닫은 상태, When 다시 열면, Then 1일차는 여전히 Ready이고 받을 수 있다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 이슈 3. 출석 진행 저장과 다음 날 이어 받기

### 설명
받은 진행을 계정별로 저장해, 게임을 다시 실행해도 진행이 남는다. 다음 날에는 다음 칸을 받고, 며칠을 빠져도 이어서 받고, 7일차를 받은 다음 날에는 1일차부터 다시 받는다. 시계를 되돌리면 받을 수 없다.

**만드는 것**
- **Domain**
  - `IAttendanceRepository`를 만든다. 메서드는 `LoadClaimedCount`, `LoadLastClaimDate`, `SaveClaimedCount`, `SaveLastClaimDate`다.
  - 7일차 직후의 칸 표시 규칙을 넣는다. 오늘 7일차를 받았으면 7칸 모두 Done이다.
- **Repository**: `PlayerPrefsAttendanceRepository`
  - 키는 `{이메일}_Attendance_ClaimedCount`와 `{이메일}_Attendance_LastClaimDate`(`yyyy-MM-dd`, InvariantCulture)를 쓴다.
  - 키가 없으면 기본값(0, 없음)을 돌려준다.
- **Manager**: `AttendanceManager`
  - `Awake`에서 로그인한 이메일로 저장소를 만들고 상태를 복원한다. 로그인하지 않았으면 경고를 남기고 `LoginScene`을 연다.
  - 수령할 때는 **날짜를 먼저 저장하고, 일수를 나중에 저장**한다.

### 완료 조건

**EditMode 테스트**
- Given 어제 받은 출석, When 오늘 받을 수 있는지 보면, Then 받을 수 있고 받을 칸은 다음 칸이다.
- Given 1일차를 받고 사흘 동안 접속하지 않은 출석, When 오늘 받으면, Then 2일차를 받는다 (누적형).
- Given 받은 총 일수가 7이고 어제 받은 출석, When 오늘 받으면, Then 1일차를 받는다 (반복).
- Given 오늘 7일차를 받은 출석, When 오늘의 칸 상태를 보면, Then 7칸 모두 Done이다.
- Given 받은 총 일수가 7이고 어제 받은 출석, When 오늘의 칸 상태를 보면, Then 1일차는 Ready, 2~7일차는 Wait이다.
- Given 마지막 수령 날짜가 내일인 출석 (시계를 되돌림), When 오늘 받을 수 있는지 보면, Then 받을 수 없다.
- Given 받은 총 일수가 3인 출석, When 그 상태로 복원하면, Then 받은 총 일수는 3이다.
- Given 받은 총 일수가 음수인 상태, When 출석을 만들려 하면, Then 만들어지지 않는다 (예외).

**Play로 확인**
- Given 오늘 1일차를 받은 계정, When Play를 멈췄다가 다시 로그인해 팝업을 열면, Then 1일차는 Done이고 버튼은 꺼져 있다.
- Given 1일차를 받은 계정에서 PlayerPrefs의 마지막 수령 날짜를 어제로 고친 상태, When 팝업을 열면, Then 2일차가 Ready이고 받으면 젬이 20 는다.
- Given 받은 총 일수 2, 마지막 수령 날짜 어제로 고친 상태, When 3일차를 받으면, Then 골드가 1,000,000 는다.
- Given 받은 총 일수 7, 마지막 수령 날짜 어제로 고친 상태, When 팝업을 열면, Then 1일차가 Ready다.
- Given 마지막 수령 날짜를 내일로 고친 상태, When 팝업을 열면, Then 버튼이 꺼져 있다.
- Given 계정 A에서 1일차를 받은 뒤, When 계정 B로 로그인해 팝업을 열면, Then 계정 B는 1일차가 Ready다.
- Given 받기를 누른 뒤, When PlayerPrefs를 보면, Then 두 키가 모두 저장되어 있다.
- Given 로그인하지 않고 GameScene에서 바로 Play, When 시작하면, Then 경고가 남고 `LoginScene`이 열린다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 이슈 4. HUD 알림 점과 입장 시 자동 열기

### 설명
오늘 받을 보상이 있으면 HUD의 `RedDot`이 켜지고, GameScene에 들어올 때 출석 팝업이 한 번 자동으로 열린다. 받고 나면 `RedDot`이 꺼진다.

**만드는 것**
- **UI**: `UI_AttendanceButton`
  - `Start`에서 `OnAttendanceChanged`를 구독하고 현재 값으로 `RedDot`을 맞춘다. `RedDot`은 `ClaimAttendanceUseCase.CanExecute()`로 켜고 끈다.
  - 받을 수 있으면 `Start`에서 팝업을 한 번 연다.
  - `OnDestroy`에서 구독을 해제한다. 이때 Manager가 이미 사라졌을 수 있으니 `null`부터 확인한다.
- Domain은 바꾸지 않는다. 받을 수 있는지는 이슈 2~3의 `CanClaim`을 그대로 쓴다.

### 완료 조건

**EditMode 테스트**
- 이 이슈에서는 Domain이 바뀌지 않는다. Given 이슈 1~3의 테스트, When EditMode 테스트를 돌리면, Then 모두 통과한다.

**Play로 확인**
- Given 오늘 받지 않은 계정, When 로그인해 GameScene에 들어가면, Then 출석 팝업이 자동으로 한 번 열리고 HUD의 `RedDot`이 켜져 있다.
- Given 오늘 이미 받은 계정, When 로그인해 GameScene에 들어가면, Then 팝업이 열리지 않고 `RedDot`이 꺼져 있다.
- Given 자동으로 열린 팝업, When `ClaimButton`을 누르면, Then `RedDot`이 바로 꺼진다.
- Given 자동으로 열린 팝업을 받지 않고 닫은 상태, When HUD를 보면, Then `RedDot`이 켜져 있고 버튼으로 다시 열어 받을 수 있다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 이슈 5. 앱 복귀 시 날짜 다시 확인

### 설명
게임을 켜 둔 채 백그라운드로 보냈다가 날이 바뀐 뒤 돌아오면, 받을 수 있게 된 것을 `RedDot`으로 알린다. 팝업은 자동으로 열지 않는다. 매 프레임 확인하지 않고, 팝업을 열 때와 앱이 복귀할 때와 버튼을 누를 때만 다시 계산한다.

**만드는 것**
- **Manager**: `AttendanceManager.OnApplicationPause(false)`에서 오늘 받을 수 있는지 다시 확인한다. 이전과 달라졌을 때만 `OnAttendanceChanged`를 한 번 낸다.
- **UI**: 새로 만드는 것은 없다. 이슈 4의 `UI_AttendanceButton`이 이벤트를 받아 `RedDot`을 갱신한다.

### 완료 조건

**EditMode 테스트**
- Given 어제 받은 출석, When 어제 날짜와 오늘 날짜로 각각 받을 수 있는지 보면, Then 어제는 받을 수 없고 오늘은 받을 수 있다. 같은 엔티티가 넣어 준 날짜만으로 판정이 바뀐다는 뜻이다.
- Given 이슈 1~4의 테스트, When EditMode 테스트를 돌리면, Then 모두 통과한다.

**Play로 확인** (Editor에서는 백그라운드 전환을 그대로 재현하기 어렵다. 기기 빌드에서 확인한다)
- Given 오늘 받은 뒤 `RedDot`이 꺼진 상태로 앱을 백그라운드로 보내고 자정이 지남, When 앱으로 돌아오면, Then `RedDot`이 켜지고 팝업은 열리지 않는다.
- Given 날짜가 바뀌지 않은 채 백그라운드에 갔다 옴, When 앱으로 돌아오면, Then `RedDot`과 화면이 그대로다.
- Given 23:59에 팝업을 연 채 자정이 지남, When 팝업을 닫았다가 다시 열면, Then 다음 칸이 Ready이고 받을 수 있다.
- Given 23:59에 받을 수 있는 상태로 팝업을 열고 00:00이 지난 뒤, When `ClaimButton`을 누르면, Then 누른 순간의 날짜로 기록된다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 이슈 6. 깨진 출석 데이터 복구

### 설명
저장된 마지막 수령 날짜가 깨져 있으면 "오늘 받은 것"으로 보고 오늘은 받을 수 없게 한다. 고친 날짜는 바로 저장해서 다음 날부터 정상으로 받게 한다. 받은 총 일수가 깨졌거나 음수이면 0으로 본다.

**만드는 것**
- **Domain**
  - `LastClaimDate`에 "깨짐" 상태를 더한다.
  - 엔티티를 복원할 때 오늘 날짜를 받아 "깨짐"을 오늘로 바꾸고, 바꿨는지를 알려 준다.
- **Repository**: `PlayerPrefsAttendanceRepository`
  - 날짜 키가 있는데 `yyyy-MM-dd`로 읽히지 않으면 "깨짐"을 돌려준다.
  - 받은 총 일수가 읽히지 않거나 음수이면 0을 돌려준다.
  - 어느 경우에도 예외는 던지지 않는다.
- **Manager**: 복원하면서 날짜를 고쳤으면 고친 날짜를 바로 저장한다.

### 완료 조건

**EditMode 테스트**
- Given 깨진 마지막 수령 날짜, When 오늘 날짜로 출석을 복원하면, Then 마지막 수령 날짜는 오늘이고 고쳤다고 알려 준다.
- Given 깨진 날짜로 복원한 출석, When 오늘 받을 수 있는지 보면, Then 받을 수 없다.
- Given 깨진 날짜로 복원한 출석, When 다음 날 받을 수 있는지 보면, Then 받을 수 있고 받을 칸은 받은 총 일수 기준의 다음 칸이다.
- Given 정상이거나 없는 마지막 수령 날짜, When 오늘 날짜로 복원하면, Then 날짜는 그대로이고 고치지 않았다고 알려 준다.
- Given 이슈 1~5의 테스트, When EditMode 테스트를 돌리면, Then 모두 통과한다.

**Play로 확인**
- Given PlayerPrefs의 마지막 수령 날짜를 `abc`로 고친 상태, When 로그인해 GameScene에 들어가면, Then 예외 없이 시작되고, 팝업은 자동으로 열리지 않고, `RedDot`이 꺼져 있고, 팝업을 열어도 버튼이 꺼져 있다.
- Given 위 상태로 한 번 실행한 뒤, When PlayerPrefs를 보면, Then 마지막 수령 날짜가 오늘 날짜(`yyyy-MM-dd`)로 고쳐져 있다.
- Given 고쳐진 날짜를 어제로 바꾼 상태, When 팝업을 열면, Then 다음 칸이 Ready이고 받을 수 있다.
- Given PlayerPrefs의 받은 총 일수를 `-5`로 고친 상태, When 팝업을 열면, Then 예외 없이 1일차 기준으로 보인다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

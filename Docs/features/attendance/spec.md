# 출석체크 스펙

7칸짜리 출석 보상이다. 하루에 한 칸씩 받고, 7일차를 받으면 다음 날 1일차부터 다시 시작한다.

## 1. 출석 규칙

- **누적형**이다. 빠진 날이 있어도 다음 접속 때 다음 칸을 이어서 받는다.
- 하루에 받을 수 있는 칸은 하나뿐이다.
- 7일차를 받으면 다음 날 1일차부터 반복한다. 회차가 바뀌어도 같은 보상 표를 쓴다.
- 오늘 받을 칸의 번호는 `받은 총 일수 % 7`로 구한다. 0부터 세어 0은 1일차, 6은 7일차다.

## 2. 하루를 나누는 기준

- 기준은 **기기 로컬 시간의 자정(00:00)** 이다. 날짜는 시각 없이 로컬 날짜(`DateTime.Now.Date`)로만 비교한다.
- Domain은 `DateTime.Now`를 직접 읽지 않고 "오늘 날짜"를 인자로 받는다. 테스트에서 날짜를 바꿔 넣고, 나중에 서버 시간으로 바꿀 수 있게 하기 위해서다.
- 받을 수 있는지는 마지막으로 받은 날짜와 오늘을 비교해 정한다.

| 마지막 수령 날짜 | 오늘과 비교 | 받을 수 있나 |
| --- | --- | --- |
| 없음 (한 번도 안 받음) | - | 받을 수 있다 |
| 있음 | 오늘이 더 뒤 | 받을 수 있다 |
| 있음 | 오늘과 같음 | 받을 수 없다 (이미 받음) |
| 있음 | 오늘이 더 앞 | 받을 수 없다 (시계를 되돌림) |
| 깨짐 | - | 오늘 받은 것으로 본다. 오늘은 받을 수 없고 내일부터 받을 수 있다 |

- 시계를 앞으로 돌리는 조작은 로컬에서 막지 않는다.

## 3. 보상 표

| 1일 | 2일 | 3일 | 4일 | 5일 | 6일 | 7일 |
| --- | --- | --- | --- | --- | --- | --- |
| 젬 10 | 젬 20 | 골드 1,000,000 | 젬 50 | 젬 100 | 젬 500 | 젬 1,000 |

- 칸마다 보상은 하나다 (`CurrencyType` + 수량 = `Currency`).
- 값은 `Assets/07_Data/AttendanceRewardTable.asset`(`AttendanceRewardTableSO`)에서 읽기만 하고 코드에 넣지 않는다.
- `AttendanceManager`가 시작할 때 표가 연결되지 않았거나, 칸이 7개가 아니거나, 수량이 0 이하인 칸이 있으면 무엇이 잘못됐는지 적어 예외로 알린다.
- 팝업의 `Day`·`Amount` 텍스트와 `Coin` 아이콘은 이 표를 읽어 채운다. 프리팹에 들어 있는 임시 텍스트는 쓰지 않는다.

## 4. 저장

계정마다 PlayerPrefs에 따로 저장한다. 키 형식은 Currency·Upgrade 저장소와 같다.

| 키 | 값 | 기본값 (키 없음) | 깨졌을 때 |
| --- | --- | --- | --- |
| `{이메일}_Attendance_ClaimedCount` | 받은 총 일수 (int) | 0 | 0 |
| `{이메일}_Attendance_LastClaimDate` | 마지막 수령 로컬 날짜 `yyyy-MM-dd` (InvariantCulture) | 없음 | "깨짐" 상태로 돌려준다 |

- 받은 총 일수가 깨졌다는 것은 읽히지 않거나 음수인 경우다.
- 날짜가 깨졌다는 것은 키는 있는데 `yyyy-MM-dd`로 읽히지 않는 경우다. 키가 없는 경우(새 계정)와 구별한다.
- 저장소(`PlayerPrefsAttendanceRepository`)는 예외를 던지지 않는다. 날짜를 "없음/정상/깨짐" 중 하나로 돌려주기만 하고, "깨짐을 오늘 받은 것으로 본다"는 해석은 Domain이 한다.
- 다음에 정상으로 받으면 올바른 날짜가 새로 저장되어 데이터가 저절로 복구된다.
- 저장은 바꾼 항목만 하고, 저장한 뒤 바로 `PlayerPrefs.Save()`를 부른다.
- 약속 `IAttendanceRepository`는 Domain에, 구현은 Repository에 둔다. 게임 서버 저장으로 바꿀 때는 구현만 바꾼다.

## 5. 받기 처리

- 받는 입구는 팝업의 `ClaimButton` 하나다. 칸을 눌러서는 받을 수 없다.
- `ClaimAttendanceUseCase`가 아래 순서로 처리한다.
  1. `CanExecute()`: 받는 순간의 오늘 날짜로 받을 수 있는지 다시 검사한다.
  2. `AttendanceManager`에 오늘 날짜로 수령을 기록한다. 받은 총 일수가 1 늘고, 마지막 수령 날짜가 오늘이 된다. 기록은 바로 저장하고, 받은 칸의 보상(`Currency`)을 돌려받는다.
  3. `CurrencyManager.Add(보상)`으로 재화를 지급한다.
- **출석 기록을 저장한 다음에 재화를 지급한다.** 도중에 앱이 꺼지면 보상을 한 번 못 받을 수는 있지만 두 번 받지는 않는다.
- 23:59에 팝업을 열고 00:00이 지나 눌렀다면, 누른 순간의 새 날짜로 검사하고 기록한다.

## 6. 화면 흐름

### 배치
- `UI_AttendancePopup` 프리팹을 GameScene의 `---UI---` 아래에 꺼 둔 상태로 둔다. 코드로 UI를 만들지 않는다.

### 열기·닫기
- **자동 열기**: GameScene에 들어올 때 오늘 받을 수 있으면 팝업을 한 번 연다. 이미 받았으면 열지 않는다.
- **수동 열기**: HUD의 `AttendanceButton`을 누르면 언제든 연다.
- **닫기**: `CloseButton`으로 닫는다. 받지 않고 닫아도 그날 안에는 다시 열어서 받을 수 있다.

### 칸 상태 (`Slot1`~`Slot7`)

| 상태 | 조건 | 표시 |
| --- | --- | --- |
| Done | 이번 회차에서 이미 받은 칸 | `DoneCover`, `Check` |
| Ready | 오늘 받을 수 있는 칸 | `ReadyBg`, `Highlight`, `Sparkle` |
| Wait | 아직 차례가 아닌 칸, 또는 오늘 이미 받아서 다음 차례인 칸 | 기본 |

- 이번 회차에서 받은 칸 수는 `받은 총 일수 % 7`이다. 단, 오늘 7일차를 받은 직후에는 7칸이 모두 Done으로 보인다.

### 버튼과 문구
- `ClaimButton`의 활성 여부는 `ClaimAttendanceUseCase.CanExecute()`로 정한다.
- `MessageText`는 받을 수 있을 때 "오늘 출석 보상을 받으세요.", 받은 뒤에는 "내일 다시 오세요."로 쓴다.

### HUD 알림
- `AttendanceButton`의 `RedDot`은 오늘 받을 수 있을 때만 켠다.

### 다시 그리는 시점
- 화면은 `Update`에서 값을 읽지 않는다. `AttendanceManager`의 변경 이벤트를 받을 때와 팝업을 열 때만 다시 그린다.

## 7. Edge Case

| 상황 | 처리 |
| --- | --- |
| 팝업을 열 때 | 오늘 날짜로 칸 상태와 버튼을 다시 맞춘다 |
| 앱이 백그라운드에서 복귀 (`OnApplicationPause(false)`) | 날짜를 다시 확인해 받을 수 있는지가 바뀌었으면 변경 이벤트를 낸다. `RedDot`만 갱신하고 팝업은 자동으로 열지 않는다 |
| 팝업을 연 채 자정이 넘어감 | 자정 타이머는 두지 않는다. 다시 열거나 복귀할 때 갱신한다. 그 사이 버튼은 꺼진 채로 둔다 |
| 같은 날 두 번 누름 | 두 번째는 `CanExecute`가 거짓이라 아무 일도 일어나지 않는다 |
| 시계를 되돌림 | 마지막 수령 날짜보다 앞이므로 받을 수 없다 |
| 마지막 수령 날짜가 깨짐 | 오늘 받은 것으로 본다. 오늘은 받을 수 없고 내일부터 받을 수 있다 |
| 받은 총 일수가 깨짐·음수 | 0으로 보고 1일차부터 받는다 |
| 로그인 없이 GameScene 실행 | 다른 Manager와 같이 경고를 남기고 `LoginScene`을 연다 |
| 계정이 바뀜 | 키에 이메일이 붙어 있어 계정마다 출석이 따로 관리된다 |

## 8. 코드 구조 (안)

`.claude/rules/outgame.md`를 따른다.

| 계층 | 위치 | 클래스 |
| --- | --- | --- |
| Presentation | `Assets/01_Script/UI/Attendance/` | `UI_AttendancePopup`(칸·문구·버튼), `UI_AttendanceButton`(HUD 버튼·`RedDot`·자동 열기) |
| UseCase | `OutGame/Attendance/2.UseCase/` | `ClaimAttendanceUseCase` (`CanExecute`, `Execute`) |
| Manager | `OutGame/Attendance/3.Manager/` | `AttendanceManager : SingletonBehaviour<AttendanceManager>`. 상태를 들고, 오늘 날짜를 Domain에 넘기고, `OnAttendanceChanged` 이벤트를 낸다 |
| Domain | `OutGame/Attendance/4.Domain/` | `Attendance`(엔티티: 받은 총 일수·마지막 수령 날짜, 받을 수 있는지와 받기), `IReadOnlyAttendance`, `IAttendanceRepository`, `AttendanceRewardTableSO` |
| Repository | `OutGame/Attendance/5.Repository/` | `PlayerPrefsAttendanceRepository` |

- `AttendanceManager`는 `CurrencyManager`를 부르지 않는다. 둘을 엮는 일은 `ClaimAttendanceUseCase`가 한다.
- 오늘 날짜(`DateTime.Now.Date`)를 읽는 곳은 Manager 한 곳뿐이다.

## 9. EditMode 테스트 (`Assets/01_Script/Tests/Editor/Attendance/`)

- 한 번도 안 받음이면 받을 수 있고, 받을 칸은 1일차다
- 받은 날 같은 날짜로 다시 받으면 실패한다
- 다음 날이면 다음 칸을 받는다
- 며칠 빠진 뒤에 접속해도 다음 칸을 이어서 받는다 (누적)
- 7일차를 받은 다음 날에는 1일차를 받는다 (반복)
- 오늘이 마지막 수령 날짜보다 앞이면 받을 수 없다 (시계를 되돌림)
- 날짜가 깨졌으면 오늘은 받을 수 없고 다음 날은 받을 수 있다
- 받은 총 일수가 음수이면 0으로 본다
- 받기에 성공하면 그 칸의 보상(`Currency`)을 돌려준다
- 보상 표가 7칸이 아니거나 수량이 0 이하이면 예외가 난다

## 범위 밖

- 밀린 날을 몰아서 받기, 광고를 보고 보상 두 배 받기, 서버 시간 검증, 자정 실시간 갱신

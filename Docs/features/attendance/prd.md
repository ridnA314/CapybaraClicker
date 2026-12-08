# 출석체크 PRD

- 원본 기능 정의서: [spec-original.md](spec-original.md)
- 확정 스펙: [spec.md](spec.md)

## 1. 개요

### 배경
하루에 한 번 게임에 접속하는 것만으로 보상을 주어, 플레이어가 매일 게임을 다시 찾게 만든다.

### 목표
- 7일을 한 주기로, 하루에 한 칸씩 정해진 보상(골드·젬)을 준다.
- 하루를 빠져도 진행이 사라지지 않는 누적형으로 만들어, 복귀한 플레이어에게 부담을 주지 않는다.
- 하루에 두 번 받거나 시계를 되돌려 받는 일을 막는다.

### 요약

| 항목 | 내용 |
| --- | --- |
| 주기 | 7일. 7일차를 받으면 다음 날 1일차부터 반복한다 |
| 진행 방식 | 누적형. 빠진 날이 있어도 다음 칸을 이어서 받는다 |
| 하루 기준 | 기기 로컬 자정 |
| 수령 방법 | 출석 팝업의 `ClaimButton` |
| 저장 | 계정(이메일)별 PlayerPrefs |

### 보상 표

| 1일 | 2일 | 3일 | 4일 | 5일 | 6일 | 7일 |
| --- | --- | --- | --- | --- | --- | --- |
| 젬 10 | 젬 20 | 골드 1,000,000 | 젬 50 | 젬 100 | 젬 500 | 젬 1,000 |

## 2. 사용자 스토리

| ID | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| US-01 | 플레이어로서, 오늘 받을 보상이 있으면 게임에 들어오자마자 알고 싶다. | GameScene에 들어올 때 오늘 받을 수 있으면 출석 팝업이 한 번 자동으로 열린다. 이미 받았으면 열리지 않는다. |
| US-02 | 플레이어로서, 원할 때 출석 현황을 보고 싶다. | HUD의 `AttendanceButton`을 누르면 출석 팝업이 열린다. |
| US-03 | 플레이어로서, 오늘의 보상을 버튼 한 번으로 받고 싶다. | `ClaimButton`을 누르면 오늘 칸의 보상이 재화에 더해지고, 칸이 Done으로 바뀌고, 버튼이 꺼진다. |
| US-04 | 플레이어로서, 7일 동안 어떤 보상을 받는지 미리 보고 싶다. | 팝업의 7칸에 일차와 보상 종류·수량이 보상 표대로 표시된다. 받은 칸은 Done, 오늘 칸은 Ready, 나머지는 Wait로 보인다. |
| US-05 | 플레이어로서, 하루를 빠져도 진행이 사라지지 않기를 바란다. | 며칠 뒤에 접속해도 지난번 다음 칸을 받는다. |
| US-06 | 플레이어로서, 7일을 다 받은 뒤에도 계속 보상을 받고 싶다. | 7일차를 받은 다음 날에는 1일차를 받는다. |
| US-07 | 플레이어로서, 팝업을 그냥 닫아도 보상을 잃지 않기를 바란다. | 받지 않고 닫아도 그날 안에는 다시 열어서 받을 수 있다. |
| US-08 | 플레이어로서, 받을 보상이 남아 있는지 HUD에서 바로 알고 싶다. | 오늘 받을 수 있을 때만 `AttendanceButton`의 `RedDot`이 켜진다. 앱에 복귀했을 때 날짜가 바뀌었으면 다시 켜진다. |
| US-09 | 운영자로서, 하루에 두 번 받거나 시계를 되돌려 받는 일을 막고 싶다. | 같은 날, 또는 마지막으로 받은 날짜보다 앞선 날짜에는 받을 수 없다. 저장된 날짜가 깨졌으면 그날은 받을 수 없고 다음 날부터 받을 수 있다. |
| US-10 | 기획자로서, 코드를 고치지 않고 보상 값을 바꾸고 싶다. | 보상은 `07_Data`의 `AttendanceRewardTable.asset`에서 읽는다. 칸이 7개가 아니거나 수량이 0 이하이면 시작할 때 예외로 알린다. |

## 3. 기술 결정

ADR 형식(Context / Decision / Alternatives / Consequences)으로 남긴다. 전체 구조는 세 안을 비교한 뒤 **A안(엔티티형)** 으로 정했다 (ADR-001). 나머지 결정은 A안을 전제로 한다.

### ADR-001. 출석을 엔티티형 구조로 만든다 (A안)

- **Context**
  - 출석은 "받은 총 일수"와 "마지막 수령 날짜"라는 오래 남는 상태를 가지고, 수령할 때마다 그 상태가 바뀐다.
  - 아웃게임은 `.claude/rules/outgame.md`의 5계층(Presentation → UseCase → Manager → Domain, Repository → Domain)을 따른다.
  - 이미 세 가지 패턴이 있다. Upgrade는 엔티티 + `IReadOnly` 약속이고, Currency는 불변 값 객체이고, Account는 `IAuthService` 서비스 약속이다.
  - 나중에 게임 서버가 날짜 판정을 맡을 수 있다.
- **Decision**
  - Domain에 엔티티 `Attendance`를 두고 상태는 `private set`으로 막는다. 바깥에는 `IReadOnlyAttendance`로 읽기만 내어 준다.
  - 규칙(`CanClaim`, `TryClaim`, `GetSlotState`)은 모두 엔티티 안에 두고, 오늘 날짜를 인자로 받는다.
  - `AttendanceManager`가 엔티티를 들고, 상태를 바꾸는 유일한 입구가 되고, 바꾼 뒤 저장하고 이벤트를 한 번 낸다.
  - 파일 배치는 다음과 같다.
    - `4.Domain`: `Attendance`, `IReadOnlyAttendance`, `LastClaimDate`, `AttendanceSlotState`, `IAttendanceRepository`, `AttendanceRewardTableSO`
    - `5.Repository`: `PlayerPrefsAttendanceRepository`
    - `3.Manager`: `AttendanceManager`
    - `2.UseCase`: `ClaimAttendanceUseCase`
    - `UI/Attendance`: `UI_AttendancePopup`, `UI_AttendanceSlot`, `UI_AttendanceButton`
- **Alternatives**
  - **B안: 불변 상태 + 순수 규칙**. `AttendanceState` 값과 static `AttendanceRules`로 만든다. 입력과 출력을 값으로 비교할 수 있어 테스트가 가장 쉽고, 상태 모양이 서버와 주고받는 데이터와 같다. 하지만 "상태를 가진 것은 엔티티로 둔다"는 규칙과 다르고, static 규칙 클래스라는 새 패턴이 생긴다.
  - **C안: 서비스 약속**. Account처럼 `IAttendanceService`/`LocalAttendanceService`로 만든다. 서버로 갈아 끼우기는 가장 쉽다. 하지만 판정이 5계층으로 내려가 "Repository는 규칙을 갖지 않는다", "Domain은 순수 코드" 규칙을 어기고, PlayerPrefs와 `DateTime.Now`에 묶여 EditMode 테스트가 어렵다.
- **Consequences**
  - (+) Upgrade와 구조가 같아 읽고 리뷰하기 쉽다.
  - (+) 규칙이 모두 Domain에 있어 날짜를 넣는 순수 EditMode 테스트로 검증할 수 있다.
  - (−) 나중에 서버가 판정까지 맡게 되면 엔티티 규칙이 서버 규칙과 겹친다. 그때 Manager와 Repository를 다시 손봐야 한다.

### ADR-002. 진행 상태를 "받은 총 일수"와 "마지막 수령 날짜"로 들고 저장한다

- **Context**
  - 화면과 규칙에 필요한 것은 다음 네 가지다.
    - 오늘 받을 칸
    - 이번 회차에서 받은 칸
    - 오늘 이미 받았는지
    - 7일 뒤 반복
  - 진행 방식은 누적형이라 빠진 날을 기록할 필요가 없다.
- **Decision**
  - `Attendance`는 두 값을 든다.
    - `ClaimedCount`(int, 0 이상): 지금까지 받은 총 일수
    - `LastClaimDate`: 마지막 수령 날짜. 값 객체로 두고 "없음/정상/깨짐" 세 상태를 구별한다.
  - 오늘 받을 칸은 `ClaimedCount % 7`이고, 받으면 `ClaimedCount`가 1 늘고 `LastClaimDate`가 오늘이 된다.
  - 칸 상태(`AttendanceSlotState`: Done/Ready/Wait)는 `GetSlotState(slot, today)`가 정한다.
    - 이번 회차에서 받은 칸 수는 `ClaimedCount % 7`이다.
    - 오늘 7일차를 받은 직후(`ClaimedCount > 0`, `% 7 == 0`, 오늘 받음)에는 7칸을 모두 Done으로 본다.
  - 한 회차의 칸 수 7은 Domain의 상수 `Attendance.SlotCount`로 둔다. 프리팹의 `Slot1`~`Slot7`과 맞춘 값이다.
- **Alternatives**
  - **회차 안의 칸 번호(0~6)만 저장**: 반복할 때 0으로 되돌리는 코드가 따로 필요하고, 지금까지 받은 일수 정보가 사라진다.
  - **날짜별 수령 기록 목록 저장**: 저장할 데이터가 날마다 늘어나는데, 누적형에서는 마지막 날짜 하나면 충분하다.
- **Consequences**
  - (+) 숫자 하나로 몇 주차, 몇 일차인지 모두 알 수 있고 반복이 `% 7` 하나로 끝난다.
  - (−) 7일차를 받은 직후의 칸 표시에는 예외 규칙이 한 군데 생긴다. 이 규칙은 엔티티 안에만 둔다.

### ADR-003. 하루 기준을 기기 로컬 자정으로 하고, 오늘 날짜는 인자로 넣어 준다

- **Context**
  - 시간을 알려 줄 서버가 없다.
  - 테스트에서 날짜를 마음대로 바꿔 넣어야 하고, 나중에 서버 시간으로 바꿀 수 있어야 한다.
- **Decision**
  - 하루 기준은 기기 로컬 시간의 자정이다. 비교는 시각 없이 날짜(`DateTime.Date`)로만 한다.
  - `DateTime.Now.Date`를 읽는 곳은 `AttendanceManager`의 `Today` 한 곳뿐이다.
  - 엔티티의 모든 판정 메서드는 `DateTime today`를 인자로 받는다.
- **Alternatives**
  - **UTC 자정**: 모든 유저가 같은 시각에 바뀌지만, 국내 유저에게는 오전 9시에 날이 바뀌어 어색하다.
  - **서버 시간**: 조작에 가장 강하지만 지금은 서버가 없다.
  - **엔티티가 `DateTime.Now`를 직접 읽음**: EditMode 테스트에서 날짜를 바꿀 수 없다.
- **Consequences**
  - (+) 서버가 날짜만 알려 주는 방식으로 바뀌면 `Today` 한 곳만 고치면 된다.
  - (−) 시계를 앞으로 돌리는 조작은 막지 못한다.
  - (−) 기기 시간대를 바꾸면 하루가 짧아지거나 길어질 수 있다. 이것도 받아들인다.

### ADR-004. 시계를 되돌렸거나 날짜가 깨졌으면 받을 수 없게 한다

- **Context**
  - 로컬 시간이라 시계를 되돌려 같은 칸을 다시 받으려는 조작이 가능하다.
  - 저장 값이 깨질 수 있다. `outgame.md` 규칙에 따라 불러올 때는 예외 대신 기본값을 돌려줘야 한다.
- **Decision**
  - `today < LastClaimDate`이면 받을 수 없다.
  - 저장소는 날짜 키가 없으면 "없음", 키는 있는데 `yyyy-MM-dd`로 읽히지 않으면 "깨짐"을 돌려준다. 예외는 던지지 않는다.
  - "깨짐"은 Domain이 "오늘 받은 것"으로 해석한다. 엔티티를 복원할 때 오늘 날짜를 넣어 `LastClaimDate`를 오늘로 둔다.
  - `AttendanceManager`는 복원하면서 "깨짐"을 오늘로 바꿨으면 **고친 날짜를 바로 저장한다**. 저장하지 않으면 다음 날 불러올 때 또 "깨짐 → 그날 받음"이 되어 영원히 받지 못하기 때문이다.
  - `ClaimedCount`가 읽히지 않거나 음수이면 저장소가 0을 돌려준다.
- **Alternatives**
  - **깨짐을 "한 번도 안 받음"으로 봄**: 저장 값을 일부러 망가뜨려 하루에 두 번 받는 꼼수가 생긴다.
  - **깨지면 영구 잠금**: 꼼수는 막지만 정상 유저도 복구할 방법이 없다.
- **Consequences**
  - (+) 하루에 두 번 받는 일과 시계를 되돌리는 조작을 막는다.
  - (+) 데이터가 깨져도 다음 날 저절로 복구된다.
  - (−) 데이터가 깨진 정상 유저는 최대 하루치를 손해 본다.

### ADR-005. 보상 표를 ScriptableObject 기획 값으로 둔다

- **Context**
  - `outgame.md`는 기획 값을 `07_Data`의 ScriptableObject에서 읽고 코드에 넣지 말라고 정한다.
  - 프리팹에 들어 있는 임시 텍스트는 실제 보상과 다르다.
- **Decision**
  - `AttendanceRewardTableSO`(4.Domain)에 칸 7개를 둔다. 칸마다 `CurrencyType`과 수량이 있다.
  - 에셋은 `Assets/07_Data/AttendanceRewardTable.asset`이다.
  - 각 칸은 `Currency` 값 객체로 바꿔 쓴다.
  - `AttendanceManager`는 시작할 때 아래 경우를 모두 모아 예외 하나로 알린다. `UpgradeManager`와 같은 방식이다.
    - 표가 연결되지 않음
    - 칸이 `SlotCount`(7)개가 아님
    - 재화 종류가 정의되지 않음
    - 수량이 0 이하
  - 화면은 `AttendanceManager`의 `GetReward(slot)`로 보상을 읽어 `Day`·`Amount` 텍스트와 `Coin` 아이콘을 채운다.
- **Alternatives**
  - **코드 상수**: 값을 바꿀 때마다 코드를 고쳐야 하고 규칙에도 어긋난다.
  - **프리팹 텍스트 그대로 사용**: 화면에 보이는 값과 실제로 지급하는 값이 어긋날 수 있다.
- **Consequences**
  - (+) 기획자가 에셋만 고쳐 보상을 바꿀 수 있고, 잘못된 표는 시작할 때 바로 드러난다.
  - (−) 칸 수 7은 코드 상수와 프리팹이 함께 정한다. 표만 고쳐서 칸 수를 바꿀 수는 없다.

### ADR-006. 계정별 PlayerPrefs에 항목별로 저장하고, 저장 방식은 약속 뒤에 숨긴다

- **Context**
  - Currency와 Upgrade는 `{이메일}_...` 키로 PlayerPrefs에 계정별로 저장하고, Manager가 `Awake`에서 저장소 구현을 만든다.
  - 나중에 게임 서버 저장으로 바꿀 수 있다.
- **Decision**
  - 약속 `IAttendanceRepository`는 Domain에 둔다. 메서드는 `LoadClaimedCount`, `LoadLastClaimDate`, `SaveClaimedCount`, `SaveLastClaimDate` 네 개다.
  - 구현 `PlayerPrefsAttendanceRepository`는 키 두 개를 쓴다.
    - `{이메일}_Attendance_ClaimedCount`: int
    - `{이메일}_Attendance_LastClaimDate`: `yyyy-MM-dd`, InvariantCulture
  - 저장할 때마다 `PlayerPrefs.Save()`를 바로 부른다.
  - 수령할 때는 **날짜를 먼저 저장하고 그다음 일수를 저장한다**. 두 저장 사이에 앱이 꺼지면 그날 진행 하루를 잃을 수는 있지만, 같은 날 두 번 받지는 않는다.
  - `AttendanceManager`가 `Awake`에서 로그인한 이메일로 구현을 만든다. 만든 뒤에는 약속 타입으로만 들고 쓴다.
- **Alternatives**
  - **한 키에 `"count|date"`로 묶어 통째로 저장 (B안 방식)**: 두 값이 한 번에 저장되지만, 기존 저장소들의 "바뀐 항목만 저장" 모양과 다르다.
  - **지금 바로 서버 저장**: 서버가 없다.
- **Consequences**
  - (+) 기존 저장소와 모양이 같고, 서버로 바꿀 때 구현만 교체하면 된다.
  - (−) 두 키가 따로 저장되어 순간적으로 어긋날 수 있다. 저장 순서로 피해를 "중복 수령 없음" 쪽으로 제한한다.

### ADR-007. 출석 기록을 저장한 다음에 재화를 지급한다

- **Context**
  - 수령은 `AttendanceManager`(기록)와 `CurrencyManager`(지급) 두 곳에 걸친다.
  - Manager끼리는 서로 부르지 않는다.
  - 두 저장을 묶는 트랜잭션이 없다.
- **Decision**
  - `ClaimAttendanceUseCase`가 아래 순서로 처리한다.
    1. `CanExecute()`: 누르는 순간의 오늘 날짜로 받을 수 있는지 다시 검사한다.
    2. `AttendanceManager.TryClaim(out Currency reward)`: 기록하고 저장한 뒤 이벤트를 낸다.
    3. `CurrencyManager.Add(reward)`: 재화를 지급한다.
- **Alternatives**
  - **지급 먼저, 기록 나중**: 두 단계 사이에 앱이 꺼지면 같은 보상을 두 번 받을 수 있다.
  - **두 저장을 묶는 트랜잭션**: 지금의 Manager별 저장소 구조로는 만들 수 없다.
- **Consequences**
  - (+) 보상을 두 번 받는 일은 없다.
  - (+) Manager끼리 서로 부르지 않는다는 규칙을 지킨다.
  - (−) 기록과 지급 사이에 앱이 꺼지면 그날 보상을 한 번 잃는다. 두 저장 모두 바로 디스크에 쓰므로 그럴 가능성은 아주 작다.

### ADR-008. 매 프레임 확인하지 않고 정해진 시점에만 다시 계산한다

- **Context**
  - 화면은 `Update`에서 값을 읽지 않고 이벤트가 올 때만 다시 그린다.
  - 그래서 게임을 켜 둔 채 자정이 지나도 "오늘 받을 수 있는지"가 저절로 다시 계산되지 않는다.
- **Decision**
  - 아래 세 시점에만 다시 계산한다.
    - **팝업을 열 때**: `UI_AttendancePopup`이 오늘 날짜로 칸 상태와 버튼을 다시 맞춘다.
    - **앱이 백그라운드에서 돌아올 때**: `AttendanceManager.OnApplicationPause(false)`에서 날짜를 다시 확인한다. 받을 수 있는지가 바뀌었으면 `OnAttendanceChanged`를 낸다. 이때 `RedDot`만 갱신하고 팝업은 열지 않는다.
    - **`ClaimButton`을 누를 때**: `Execute`가 그 순간의 날짜로 다시 검사하고 기록한다.
  - 자동 열기는 GameScene에 들어올 때 `UI_AttendanceButton.Start`에서 한 번만 한다.
- **Alternatives**
  - **`Update`에서 날짜 폴링**: 화면 규칙에 어긋나고 매 프레임 쓸데없는 일을 한다.
  - **자정 타이머**: 코드는 늘어나는데, 앱을 켜 둔 채 자정을 넘기는 경우가 드물어 얻는 것이 적다.
  - **복귀할 때 팝업 자동 열기**: 플레이를 방해한다.
- **Consequences**
  - (+) 유저가 실제로 행동하는 시점은 모두 덮고, 받는 순간 다시 검사하므로 하루에 두 번 받는 일이 없다.
  - (−) 팝업을 연 채 자정이 넘어가면, 다시 열거나 복귀할 때까지 버튼이 꺼진 채로 남는다.

## 4. Out of Scope

- 밀린 날의 보상을 몰아서 받기
- 연속 출석 보너스, 하루를 빠지면 1일차로 돌아가는 연속형 규칙
- 회차(주차)마다 다른 보상 표
- 하루에 여러 보상을 묶어 주기
- 광고를 보고 보상 두 배 받기, 상점·결제와의 연결
- 서버 시간 검증, 시계를 앞으로 돌리는 조작 막기
- 자정에 맞춰 열린 팝업을 실시간으로 갱신하기
- 앱에 복귀했을 때 팝업 자동 열기
- Ready 칸을 눌러서 받기
- 게임 서버 저장 (지금은 PlayerPrefs만 쓴다)

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 출석 | 하루에 한 번 접속해 그날 칸의 보상을 받는 기능 | `Attendance` |
| 회차 | 1일차부터 7일차까지의 한 주기 | - |
| 일차 / 칸 | 회차 안의 하루. 팝업의 `Slot1`~`Slot7`에 대응한다 | - |
| 오늘 | 기기 로컬 시간의 날짜. 자정(00:00)에 바뀐다 | `DateTime.Now.Date` |
| 수령 | `ClaimButton`을 눌러 오늘 칸의 보상을 받는 일 | `ClaimAttendanceUseCase` |
| 받은 총 일수 | 지금까지 받은 일수의 합. `% 7`로 오늘 받을 칸을 구한다 | `ClaimedCount` |
| 마지막 수령 날짜 | 마지막으로 보상을 받은 로컬 날짜 (`yyyy-MM-dd`) | `LastClaimDate` |
| 보상 표 | 일차별 보상(재화 종류 + 수량) 7칸 | `AttendanceRewardTableSO` |
| 보상 | 한 칸에서 받는 재화 | `Currency` |
| Done | 이번 회차에서 이미 받은 칸의 상태 | - |
| Ready | 오늘 받을 수 있는 칸의 상태 | - |
| Wait | 아직 차례가 아닌 칸의 상태 | - |
| 깨진 날짜 | 저장 키는 있지만 `yyyy-MM-dd`로 읽히지 않는 마지막 수령 날짜 | - |
| 알림 점 | 오늘 받을 수 있을 때 HUD 출석 버튼에 켜지는 표시 | `RedDot` |

# 룰렛 태스크 분해

- 기준 문서: [spec.md](spec.md), [adr.md](adr.md)
- 수직 슬라이싱 원칙으로 나눴다. 각 태스크는 UI부터 Domain·기획 값까지 필요한 계층을 함께 만들어, 태스크 하나만 끝내도 Play를 누르고 Game View에서 볼 수 있는 동작이 생긴다.
- 태스크는 앞 태스크의 결과를 쓰는 순서로 놓았다. 위에서부터 차례로 진행한다.
- 완료 조건은 Given-When-Then 형식이며 두 종류로 나눈다.
  - **EditMode 테스트**: `Assets/01_Script/Tests/Editor/Roulette/`의 테스트로 확인한다. `4.Domain`을 고친 뒤에는 EditMode 테스트가 모두 통과해야 끝난 것이다. 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.
  - **Play로 확인**: EditMode 테스트로 확인할 수 없어서 Unity Editor의 Play로 Game View(세로 1080×2400)에서 확인한다.
- 특정 칸이 나오는지 확인할 때는 Play 전에 `RouletteTable` 에셋에서 한 칸만 가중치를 남기고 나머지를 0으로 둔다. 확인 뒤에는 기획 값(35/25/18/12/7/3)으로 되돌린다.
- 코드 자리는 `Assets/01_Script/OutGame/Roulette/{2.UseCase, 3.Manager, 4.Domain, 5.Repository}`, `Assets/01_Script/UI/Roulette`이다 (adr.md 「한눈에 보기」).

## 진행 순서

| # | 태스크 | Play에서 보이는 동작 | 앞 태스크에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 룰렛 팝업에서 돌려 젬 받기 | HUD 룰렛 버튼으로 팝업을 열고, 「돌리기」를 누를 때마다 젬이 오르고 남은 횟수가 3 → 0으로 줄어든다. 0이 되면 버튼이 꺼지고 `RedDot`이 사라진다 | - |
| 2 | 휠 회전 연출과 회전 중 잠금 | 「돌리기」를 누르면 휠이 4초 동안 5바퀴 넘게 돌다 감속해 뽑힌 칸에 멈추고, 그동안 돌리기·닫기 버튼이 막힌다. 멈춘 뒤 「젬 {n} 획득!」이 보인다 | 1의 `OnSpun`, `RouletteManager`, `UI_RoulettePopup` |
| 3 | 계정별 저장, 날짜 복원, 잘못된 값 막기 | 앱을 껐다 켜도 남은 횟수가 유지되고, 날짜가 바뀌면 3회로 돌아온다. 시계를 되돌리거나 저장 값이 깨져도 횟수가 다시 채워지지 않고, 잘못된 기획 값은 시작할 때 Console 예외로 드러난다 | 1의 `Roulette`, `RouletteTable`, `RouletteManager` |

---

## 태스크 1. 룰렛 팝업에서 돌려 젬 받기

### 설명
HUD 상단 우측(출석 버튼 왼쪽)의 룰렛 버튼을 누르면 `UI_RoulettePopup`이 열린다. 칸 6개의 `Amount`에는 SO의 젬 수량이 보이고, 「돌리기」를 누르면 가중치로 칸 하나가 뽑혀 그 칸의 젬이 바로 지급된다. 남은 횟수는 하루 3회에서 하나씩 줄고, 0이 되면 「돌리기」가 꺼지고 「내일 다시 오세요.」가 보인다.

이 태스크에서는 **휠이 돌지 않는다.** 누르는 즉시 `MessageText`에 「젬 {n} 획득!」을 보인다 (회전은 태스크 2). 상태는 **메모리에만** 두어, Play를 다시 누르면 3회로 돌아온다 (저장은 태스크 3). 날짜가 바뀌면 복원하는 규칙은 엔티티에 넣고 EditMode 테스트로만 확인한다.

**만드는 것**
- **Domain** (`OutGame/Roulette/4.Domain`)
  - `RouletteSlotSpec` (직렬화 가능한 칸 한 줄): 젬 수량, 가중치.
  - `RouletteTableSO`: `[CreateAssetMenu]`. 칸 목록, `DailyMaxCount`, `SpinDuration`, `MinTurns`를 들고 읽기 프로퍼티만 내어 준다. 네 값을 모두 이 태스크에서 만든다 (뒤 태스크에서 SO 모양이 바뀌지 않게).
  - `RouletteTable`: 검사를 통과한 표. `const int SlotCount = 6`, `TotalWeight`, `DailyMaxCount`, `SpinDuration`, `MinTurns`, `Currency GetReward(int slot)`(`CurrencyType.Gem`), `int PickSlot(int roll)`. 값 검사는 태스크 3에서 더한다.
  - `RouletteSpinResult` (값 객체): 칸 번호, 보상(`Currency`).
  - `LastSpinDate` (값 객체): "없음/정상" 두 상태. "깨짐"은 태스크 3에서 더한다.
  - `IReadOnlyRoulette`: `UsedCount`, `LastSpinDate`.
  - `Roulette : IReadOnlyRoulette`: `new Roulette(int dailyMax)`는 한 번도 안 돌린 상태. `GetRemaining(today)`, `CanSpin(today)`, `TrySpin(today)`.
    - 남은 횟수: 없음이거나 `today > LastSpinDate`이면 `dailyMax`, 아니면 `max(0, dailyMax − UsedCount)`.
    - `TrySpin`: 날짜가 지났으면 `UsedCount`를 0으로 보고 1 늘리고, `LastSpinDate`를 `today`로 둔다.
- **Manager** (`OutGame/Roulette/3.Manager`): `RouletteManager : SingletonBehaviour<RouletteManager>`
  - `[SerializeField] private RouletteTableSO _table`
  - `Awake`: `base.Awake()` 뒤 표로 `RouletteTable`과 `Roulette`을 만든다.
  - `Today`(`DateTime.Now.Date`를 읽는 유일한 곳), `IReadOnlyRoulette Current`(하루 최대 횟수는 `Current.DailyMax`로 읽는다), `GetRemaining()`, `CanSpin()`, `GetReward(slot)`, `SpinDuration`, `MinTurns`.
  - `TrySpin(out RouletteSpinResult result)`: `Random.Range(0, TotalWeight)`로 `PickSlot` → `Roulette.TrySpin(Today)` → `OnRouletteChanged` → `OnSpun` 순서로 낸다.
  - `event Action<IReadOnlyRoulette> OnRouletteChanged`, `event Action<RouletteSpinResult> OnSpun`.
- **UseCase** (`OutGame/Roulette/2.UseCase`): `SpinRouletteUseCase`
  - `CanExecute()`: `RouletteManager.Instance.CanSpin()`.
  - `Execute()`: `CanExecute` → `TrySpin(out result)` → `CurrencyManager.Instance.Add(result.Reward)`. `bool`만 돌려준다.
- **UI** (`UI/Roulette`)
  - `UI_RoulettePopup`: `Amount0`~`Amount5`, `RemainingText`, `MessageText`, `SpinButton`, `CloseButton`을 연결한다.
    - 열 때(`Open`) 칸 수량, `남은 횟수: {남은}/{최대}`, 버튼, 문구(대기 「룰렛을 돌려 보상을 받으세요.」 / 0회 「내일 다시 오세요.」)를 다시 그린다.
    - `OnRouletteChanged`로 남은 횟수와 `SpinButton` 활성을, `OnSpun`으로 「젬 {n} 획득!」을 그린다.
    - `CloseButton`은 팝업을 끈다.
  - `UI_RouletteButton`: 누르면 팝업을 켠다. `RedDot`은 남은 횟수 ≥ 1일 때만 켠다. 자동 열기는 없다.
- **씬·프리팹 / Data**
  - `Assets/07_Data/RouletteTable.asset`: 칸 젬 1/2/3/5/10/30, 가중치 35/25/18/12/7/3, 최대 3회, 회전 4초, 최소 5바퀴.
  - GameScene `---Manager---` 아래에 `RouletteManager`를 두고 `RouletteTable`을 연결한다.
  - `UI_RoulettePopup`을 GameScene `---UI---` 아래에 꺼 둔 상태로 둔다.
  - `HUD` 프리팹의 상단 우측, 출석 버튼 왼쪽에 `UI_RouletteButton`을 둔다.
- **문서**: CLAUDE.md 「만들지 않는 것」에서 룰렛을 빼고 용어 표에 `룰렛 | RouletteManager`를 더한다. `.claude/rules/outgame.md`에 "상태 변경 이벤트와 따로 사건 이벤트를 낼 수 있다"(adr.md ADR-004)를 적는다.

### 완료 조건

**EditMode 테스트**
- Given 최대 3으로 새로 만든 룰렛, When 오늘 남은 횟수를 읽으면, Then 3이고 `CanSpin`은 참이다.
- Given 새 룰렛, When 오늘 `TrySpin`을 한 번 하면, Then `true`를 돌려주고 남은 횟수 2, `UsedCount` 1, `LastSpinDate`는 오늘이다.
- Given 오늘 세 번 돌린 룰렛, When 오늘 `TrySpin`을 하면, Then `false`를 돌려주고 `UsedCount`는 3 그대로다.
- Given 어제 세 번 돌린 룰렛, When 오늘 남은 횟수를 읽으면, Then 3이다.
- Given 어제 한 번만 돌린 룰렛, When 오늘 남은 횟수를 읽으면, Then 3이다 (쓰지 않은 횟수가 넘어오지 않는다).
- Given 어제 세 번 돌린 룰렛, When 오늘 `TrySpin`을 하면, Then `UsedCount`가 1이고 `LastSpinDate`가 오늘이다.
- Given 가중치 35/25/18/12/7/3인 표, When `PickSlot`에 0, 34, 35, 59, 60, 77, 78, 89, 90, 96, 97, 99를 넣으면, Then 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5다.
- Given 가중치 0/0/0/0/1/0인 표, When `PickSlot(0)`을 하면, Then 4다.
- Given 가중치 합이 100인 표, When `PickSlot`에 -1이나 100을 넣으면, Then 예외가 난다.
- Given 젬 1/2/3/5/10/30 표, When `GetReward(5)`를 읽으면, Then 젬 30(`CurrencyType.Gem`)이다.

**Play로 확인**
- Given 로그인한 뒤 GameScene, When HUD 상단 우측을 보면, Then 출석 버튼 왼쪽에 룰렛 버튼이 있고 `RedDot`이 켜져 있으며 팝업은 자동으로 열리지 않는다.
- Given GameScene, When 룰렛 버튼을 누르면, Then 팝업이 열리고 칸에 1, 2, 3, 5, 10, 30, `남은 횟수: 3/3`, 「룰렛을 돌려 보상을 받으세요.」가 보인다.
- Given 팝업이 열린 상태, When 「돌리기」를 누르면, Then HUD 젬이 뽑힌 칸만큼 오르고 「젬 {n} 획득!」과 `남은 횟수: 2/3`이 보인다.
- Given 가중치를 0/0/0/0/1/0으로 바꾼 표, When 「돌리기」를 누르면, Then 매번 「젬 10 획득!」이고 젬이 10씩 오른다.
- Given 세 번 돌린 상태, When 화면을 보면, Then `남은 횟수: 0/3`, 「돌리기」가 꺼져 있고 HUD `RedDot`이 꺼져 있다.
- Given 0회인 상태, When 팝업을 닫았다 다시 열면, Then 팝업은 열리고 「내일 다시 오세요.」가 보인다.
- Given 팝업이 열린 상태, When `CloseButton`을 누르면, Then 팝업이 닫힌다.
- Given 세로 화면(1080×2400) Game View, When 룰렛 버튼과 팝업을 보면, Then 다른 HUD 요소와 겹치지 않는다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 태스크 2. 휠 회전 연출과 회전 중 잠금

### 설명
「돌리기」를 누르면 결과는 이미 정해진 채(태스크 1) `Wheel`이 시계 방향으로 4초 동안 최소 5바퀴를 돌고 감속해 뽑힌 칸의 가운데가 `Pin` 아래에 오도록 멈춘다. 다음 회전은 지난번에 멈춘 각도에서 이어서 시작한다. 회전 중에는 「돌리기」와 `CloseButton`을 누를 수 없고 `MessageText`는 비어 있다. 멈춘 뒤에 「젬 {n} 획득!」을 보인다. 젬과 `RemainingText`는 누르는 순간 바뀐다 (스펙 4절).

**만드는 것**
- **UI** (`UI/Roulette`)
  - `UI_RouletteWheel` (`Wheel`에 붙임)
    - `Spin(int slot, float duration, int minTurns, Action onFinished)`: 코루틴에서 `Time.deltaTime`으로 진행하고 ease-out(`1 − (1 − t)³`)으로 감속한다.
    - `static float CalculateTargetAngle(float currentAngle, int slot, int slotCount, int minTurns)`: 시계 방향으로 `minTurns`바퀴 + 현재 각도에서 목표 칸 가운데까지의 거리.
    - 칸 0의 각도와 칸 간격(60°)은 프리팹의 `Roulette_Wheel` 그림과 `Amount0`~`Amount5` 위치를 보고 정해 `[SerializeField]`로 둔다. 정한 값을 이 태스크 문서에 적는다.
    - **정한 값** (구현 뒤 기록)
      - 각도 기준: 휠 위쪽 `Pin`을 0°로 두고 **반시계 방향**으로 잰다.
      - 칸 0의 가운데: `_firstSlotAngle = 30°` (`[SerializeField]`). 칸 간격: `360° / SlotCount = 60°`.
      - 칸 i의 가운데: `30° + 60° × i` → 칸 0~5가 30°, 90°, 150°, 210°, 270°, 330°.
      - 휠은 시계 방향으로 돌고, `Wheel`의 z 회전은 `−(시계 방향으로 돈 각도)`다. 멈췄을 때 z 값(360으로 나눈 나머지)은 칸 0~5가 330°, 270°, 210°, 150°, 90°, 30°다.
      - 칸 0 각도를 인자로 받으려고 `CalculateTargetAngle`에 `float firstSlotAngle`을 다섯 번째 인자로 더했다: `CalculateTargetAngle(currentAngle, slot, slotCount, minTurns, firstSlotAngle)`.
  - `UI_RoulettePopup` (고침)
    - `_isSpinning`을 든다. `SpinButton` 활성은 `SpinRouletteUseCase.CanExecute() && !_isSpinning`, `CloseButton`은 `!_isSpinning`.
    - `OnSpun`: `_isSpinning = true`, 문구를 비우고 `RouletteManager`의 `SpinDuration`, `MinTurns`로 휠을 돌린다.
    - 멈추면: `_isSpinning = false`, 「젬 {n} 획득!」을 보이고 버튼을 다시 맞춘다.
    - `OnEnable`에서 `_isSpinning`을 풀어 잠긴 채 남지 않게 한다.
- **Domain / Manager / UseCase / Data**: 바꿀 것 없음. 회전 시간·바퀴 수는 태스크 1의 SO 값을 쓴다.
- **씬·프리팹**: `UI_RoulettePopup`의 `Wheel`에 `UI_RouletteWheel`을 붙이고 팝업에 연결한다.

### 완료 조건

**EditMode 테스트**
- Given 현재 각도 0, 칸 6개, 최소 5바퀴, When 칸 0~5마다 `CalculateTargetAngle`을 부르면, Then 결과를 360으로 나눈 나머지가 각 칸 가운데 각도와 같다.
- Given 현재 각도 0, 최소 5바퀴, When 어느 칸이든 `CalculateTargetAngle`을 부르면, Then 결과와 현재 각도의 차이가 5 × 360 이상, 6 × 360 미만이다.
- Given 지난번에 멈춘 각도(예: 1830), When 다음 목표 각도를 구하면, Then 결과가 현재 각도보다 크다 (한 방향으로만 돈다).
- Given 현재 각도가 이미 목표 칸 가운데, When `CalculateTargetAngle`을 부르면, Then 정확히 5바퀴(1800)를 더 돈다.

**Play로 확인**
- Given 팝업이 열린 상태, When 「돌리기」를 누르면, Then 휠이 빠르게 돌다 점점 느려져 약 4초 뒤에 멈춘다.
- Given 가중치를 칸 하나(예: 칸 4)에만 남긴 표, When 여러 번 돌리면, Then 매번 `Pin`이 젬 10 칸의 가운데를 가리키며 멈춘다. 칸 0, 5도 같은 방법으로 확인한다.
- Given 휠이 도는 중, When 「돌리기」와 `CloseButton`을 누르면, Then 아무 일도 일어나지 않는다.
- Given 휠이 도는 중, When `MessageText`와 HUD를 보면, Then 문구는 비어 있고 젬과 `남은 횟수`는 이미 바뀌어 있다.
- Given 휠이 멈춘 뒤, When 화면을 보면, Then 「젬 {n} 획득!」이 보이고 남은 횟수가 있으면 「돌리기」가 다시 켜진다.
- Given 두 번째 회전, When 시작 순간을 보면, Then 휠이 0°로 튀지 않고 지난번에 멈춘 자리에서 이어서 돈다.
- Given 마지막(3번째) 회전이 멈춘 뒤, When 화면을 보면, Then 「젬 {n} 획득!」이 보이고 「돌리기」는 꺼져 있다. 닫았다 다시 열면 「내일 다시 오세요.」가 보인다.
- Given 휠이 도는 중 Editor 일시정지, When 다시 재생하면, Then 멈췄던 자리에서 이어서 돌고 끝까지 멈춘다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 태스크 3. 계정별 저장, 날짜 복원, 잘못된 값 막기

### 설명
룰렛 상태를 계정마다 PlayerPrefs에 저장해 Play를 다시 눌러도 남은 횟수가 유지된다. 돌릴 때는 **날짜 → 쓴 횟수** 순서로 저장한 뒤 젬을 준다 (ADR-005). 날짜가 바뀌면 3회로 돌아오고, 시계를 되돌리거나 저장 값이 깨지면 횟수가 다시 채워지지 않는다 (ADR-006). 기획 값이 잘못되면 `RouletteManager`가 시작할 때 무엇이 잘못됐는지 모아 예외 하나로 알린다 (ADR-007). 로그인 없이 GameScene을 열면 `LoginScene`으로 넘어가고, 앱이 백그라운드에서 돌아오면 날짜를 다시 확인한다.

**만드는 것**
- **Domain** (`OutGame/Roulette/4.Domain`)
  - `LastSpinDate`: "깨짐" 상태를 더한다.
  - `Roulette`
    - `TrySpin`: `LastSpinDate`를 `max(기존 날짜, today)`로 둔다 (되돌린 시계로 돌려도 날짜가 당겨지지 않음).
    - `today < LastSpinDate`이면 복원하지 않는다 (저장된 쓴 횟수 그대로).
    - `static Roulette Restore(int usedCount, bool usedCountBroken, LastSpinDate lastSpinDate, DateTime today, int dailyMax, out bool repaired)`: 날짜나 쓴 횟수가 깨졌으면 "오늘, 쓴 횟수 = 최대"로 고친다.
  - `RouletteTable` 생성자: 아래를 모두 모아 `ArgumentException` 하나를 던진다.
    - 칸이 6개가 아님
    - 수량이 0 이하
    - 가중치가 음수, 또는 가중치 합이 0 이하
    - 하루 최대 횟수, 회전 시간, 최소 바퀴 수가 0 이하
  - `IRouletteRepository`: 쓴 횟수와 날짜를 따로 불러오고 저장한다.
- **Repository** (`OutGame/Roulette/5.Repository`): `PlayerPrefsRouletteRepository`
  - 키: `{이메일}_Roulette_UsedCount`(int), `{이메일}_Roulette_LastSpinDate`(`yyyy-MM-dd`, InvariantCulture).
  - 키가 없으면 "없음"/0, 읽히지 않거나 음수이면 "깨짐"으로 돌려준다. 예외는 던지지 않는다. 저장 뒤 바로 `PlayerPrefs.Save()`.
- **Manager** (고침): `RouletteManager`
  - `Awake`: 표가 없으면 `InvalidOperationException`. 로그인 이메일이 없으면 경고를 남기고 `LoginScene`을 연다 (그 한 프레임은 저장소 없는 새 룰렛). 있으면 저장소를 만들어 `Restore`하고, `repaired`이면 바로 저장한다 (날짜 → 쓴 횟수).
  - `TrySpin`: 엔티티를 바꾼 뒤 이벤트 전에 **날짜 → 쓴 횟수** 순서로 저장한다.
  - `OnApplicationPause(false)`: 남은 횟수를 다시 계산해 달라졌을 때만 `OnRouletteChanged`를 낸다.
- **UI / UseCase / Data / 씬**: 바꿀 것 없음.

### 완료 조건

**EditMode 테스트**
- Given 오늘 두 번 돌린 룰렛, When 어제 날짜로 `TrySpin`을 하면 (시계를 되돌림), Then `LastSpinDate`는 오늘 그대로다.
- Given 마지막 날짜가 오늘이고 쓴 횟수 3, When 어제 날짜로 남은 횟수를 읽으면, Then 0이다 (복원하지 않음).
- Given 시계를 되돌려 한 번 돌린 룰렛, When 원래 날짜(오늘)로 남은 횟수를 읽으면, Then 다시 3으로 채워지지 않는다.
- Given 날짜가 깨진 저장 값, When `Restore`하면, Then `repaired`가 참이고 오늘 남은 횟수 0, 내일 남은 횟수 3이다.
- Given 쓴 횟수가 깨진 저장 값, When `Restore`하면, Then `repaired`가 참이고 오늘 남은 횟수 0이다.
- Given 정상 저장 값 (오늘, 1), When `Restore`하면, Then `repaired`가 거짓이고 남은 횟수 2다.
- Given 저장 값 (오늘, 3)을 최대 2로 `Restore`, When 남은 횟수를 읽으면, Then 0이다 (0 아래로 내려가지 않음).
- Given 칸 6개·수량·가중치·값이 모두 정상인 표, When `RouletteTable`을 만들면, Then 예외가 없다.
- Given 칸 5개, 수량 0인 칸, 음수 가중치가 섞인 표, When `RouletteTable`을 만들면, Then `ArgumentException` 하나에 세 항목이 모두 적혀 있다.
- Given 가중치가 모두 0인 표, When `RouletteTable`을 만들면, Then 가중치 합을 알리는 `ArgumentException`이 난다.
- Given 최대 횟수 0, 회전 시간 0, 최소 바퀴 수 0, When `RouletteTable`을 만들면, Then 세 항목을 모두 알린다.

**Play로 확인**
- Given 한 번 돌린 뒤 Play를 멈춘 상태, When 다시 Play를 누르고 팝업을 열면, Then `남은 횟수: 2/3`이다.
- Given 세 번 돌린 계정, When PlayerPrefs의 `{이메일}_Roulette_LastSpinDate`를 어제로 바꾸고 Play를 누르면, Then `남은 횟수: 3/3`이고 `RedDot`이 켜져 있다.
- Given 세 번 돌린 계정, When `{이메일}_Roulette_LastSpinDate`를 내일로 바꾸고 Play를 누르면 (시계를 되돌린 것과 같음), Then `남은 횟수: 0/3`이다.
- Given `{이메일}_Roulette_LastSpinDate`를 `abc`로 바꾼 계정, When Play를 누르면, Then `남은 횟수: 0/3`이고, PlayerPrefs의 날짜가 오늘로 고쳐져 있다.
- Given 계정 A로 두 번 돌린 뒤, When 계정 B로 로그인하면, Then B는 `남은 횟수: 3/3`이다.
- Given 로그인 없이 GameScene에서 바로 Play, When 시작하면, Then 경고가 남고 `LoginScene`으로 넘어가며 Console에 `NullReferenceException`이 없다.
- Given `RouletteTable`의 칸 하나 수량을 0으로 바꾼 GameScene, When Play를 누르면, Then Console에 수량이 잘못됐다는 예외가 남는다. (확인 뒤 되돌린다)
- Given `RouletteManager`에 표를 연결하지 않은 GameScene, When Play를 누르면, Then Console에 표가 연결되지 않았다는 예외가 남는다. (확인 뒤 다시 연결한다)
- Given 남은 횟수 0인 상태로 앱을 백그라운드로 보낸 뒤, When 날짜가 바뀐 상태로 돌아오면, Then `RedDot`이 켜지고 팝업은 자동으로 열리지 않는다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 태스크에서 다루지 않는 것

spec.md 9절 「범위 밖」과 같다. 회전 효과음, 결과 전용 팝업, 칸 강조, 광고·결제로 횟수 늘리기, 서버 시간·서버 추첨, 자정 실시간 갱신은 만들지 않는다.

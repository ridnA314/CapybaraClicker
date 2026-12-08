# 피버 모드 PRD

- 원본 기능 정의서: [spec-original.md](spec-original.md)
- 확정 스펙: [spec.md](spec.md)

## 1. 개요

### 배경
카피바라를 누르는 일은 같은 동작을 반복하기만 해서 금방 단조로워진다. 직접 계속 누르면 잠깐 동안 수입이 크게 늘어나는 구간을 두어, 누르는 손에 목표와 보상을 준다.

### 목표
- 직접 누른 횟수가 쌓이면 게이지로 보여 주고, 가득 차면 피버 모드로 바꾼다.
- 피버 모드 동안 모든 공격의 대미지(곧 골드)를 정해진 배율만큼 늘리고, 남은 시간을 게이지로 보여 준다.
- 클릭 수, 지속 시간, 배율을 코드를 고치지 않고 바꿀 수 있게 한다.

### 요약

| 항목 | 내용 |
| --- | --- |
| 충전 | 카피바라에 맞은 수동 클릭 1번 = 1칸. 자동 공격은 채우지 않는다 |
| 시작 | 클릭 수가 `ClicksToFever`에 닿는 순간. 그 클릭 자체는 1배 |
| 효과 | 피버 중 수동·자동 공격 모두 대미지 × `DamageMultiplier` |
| 지속 | `Duration`초 (게임 시간). 피버 중 클릭은 게이지를 바꾸지 않는다 |
| 끝 | 남은 시간이 0 이하가 되면 게이지 0%, 배너 꺼짐, 다시 충전 |
| 게이지 감소 | 없음. 쉬어도 쌓인 클릭 수는 그대로 |
| 화면 | HUD 안에 중첩한 `UI_FeverGauge` (`Fill`, `Percent`, `Banner`) |
| 저장 | 하지 않는다. 씬에 다시 들어오면 0%부터 |

### 기획 값 표

| 이름 | 값 | 자리 |
| --- | --- | --- |
| `ClicksToFever` | 30 | `Assets/07_Data/FeverTable.asset` |
| `Duration` | 8초 | 〃 |
| `DamageMultiplier` | 2 | 〃 |
| 배너 문구 | 「FEVER MODE」 | `UI_FeverGauge/Banner/Label` (프리팹) |

## 2. 사용자 스토리

| ID | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| US-01 | 플레이어로서, 카피바라를 누를 때마다 피버까지 얼마나 남았는지 보고 싶다. | 카피바라에 맞은 수동 클릭마다 `Fill`이 1/30씩 차고 `Percent`가 정수 버림 비율(예: 29번 → 96%)로 바뀐다. 오리의 자동 공격으로는 바뀌지 않는다. |
| US-02 | 플레이어로서, 게이지가 가득 차면 피버가 시작된 것을 바로 알고 싶다. | 30번째 수동 클릭 직후 `Banner`(「FEVER MODE」)가 켜지고, `Fill`이 피버용 스프라이트로 바뀌어 100%가 된다. |
| US-03 | 플레이어로서, 피버 동안 더 많은 골드를 벌고 싶다. | 피버 중 수동·자동 공격의 골드와 대미지 숫자가 그 순간 파워의 2배다. 30번째 클릭 자체는 1배다. |
| US-04 | 플레이어로서, 피버가 언제 끝나는지 보고 싶다. | 피버 중 `Fill`과 `Percent`가 남은 시간 비율로 8초 동안 100%에서 0%로 줄어든다. |
| US-05 | 플레이어로서, 피버가 끝나면 다시 피버를 노리고 싶다. | 8초 뒤 배너가 꺼지고 게이지가 원래 스프라이트로 0%가 된다. 다음 수동 클릭부터 다시 찬다. |
| US-06 | 플레이어로서, 잠깐 쉬어도 쌓은 게이지를 잃고 싶지 않다. | 누르지 않고 기다려도 충전 중 게이지는 줄지 않는다. |
| US-07 | 플레이어로서, 앱을 잠깐 내려도 피버 시간을 손해 보고 싶지 않다. | 백그라운드나 일시정지 동안에는 남은 시간이 줄지 않는다. |
| US-08 | 기획자로서, 코드를 고치지 않고 필요 클릭 수, 지속 시간, 배율을 바꾸고 싶다. | 세 값은 `FeverTable.asset`에서 읽는다. 0 이하이거나 표가 연결되지 않으면 시작할 때 예외 하나로 모두 알린다. |
| US-09 | 운영자로서, 피버가 끝나는 순간의 공격 배율이 매번 같기를 바란다. | 남은 시간이 0이 되는 프레임의 공격은 언제나 1배다. |

## 3. 기술 결정

ADR 형식(Context / Decision / Alternatives / Consequences)으로 남긴다. 전체 구조는 세 안을 비교한 뒤 **A안(엔티티형)** 에 퍼센트 계산을 static 함수로 떼어 두는 절충안을 더해 정했다 (ADR-001). 나머지 결정은 이 구조를 전제로 한다.

### ADR-001. 피버를 엔티티형 구조로 만들고, 퍼센트 계산만 static 함수로 뗀다 (A안 + 절충안)

- **Context**
  - 피버는 "쌓인 클릭 수"와 "남은 시간"이라는 상태를 가지고, 클릭과 매 프레임 시간에 따라 그 상태가 바뀐다.
  - 피버는 클릭에 묶인 짧은 상태라 인게임 기능이다. 하지만 규칙을 EditMode로 확인하려면 아웃게임처럼 Domain을 Unity와 떼어 두어야 한다.
  - 이미 있는 패턴은 셋이다. `Upgrade`·`Attendance`는 엔티티 + `IReadOnly…` 약속이고, `Currency`는 불변 값 객체이고, `Account`는 `IAuthService` 서비스 약속이다.
  - 저장하지 않고(ADR-004), 매 프레임 줄어드는 8초 타이머라서 서버가 판정할 일은 생기기 어렵다.
- **Decision**
  - 코드 자리
    - `Assets/01_Script/InGame/Fever/4.Domain`: `Fever`, `IReadOnlyFever`, `FeverRule`, `FeverTableSO`
    - `Assets/01_Script/InGame/Fever/3.Manager`: `FeverManager`
    - `Assets/01_Script/UI/Fever`: `UI_FeverGauge`
    - `Assets/01_Script/Tests/Editor/Fever`: `FeverTests`, `FeverRuleTests`
    - `2.UseCase`, `5.Repository` 폴더는 만들지 않는다.
  - 엔티티 `Fever : IReadOnlyFever`
    - 상태: `ClickCount`(int), `RemainingTime`(float). 둘 다 `private set`.
    - 읽기: `IsActive`(`RemainingTime > 0`), `DamageMultiplier`(충전 중 1, 피버 중 `rule.DamageMultiplier`), `GaugeRatio`(float 0~1), `GaugePercent`(int 0~100).
    - 바꾸기: `bool AddClick()`, `bool Tick(float deltaTime)`. 돌려주는 값은 "상태가 바뀌었는가"다.
  - 절충안: `public static int ToPercent(int value, int max)`와 `public static int ToPercent(float value, float max)`를 `Fever`에 둔다. 둘 다 `value × 100 / max`를 정수로 버리고 0~100으로 자른다. int 쪽은 정수 나눗셈으로 계산한다. `GaugePercent`는 충전 중에는 `ToPercent(ClickCount, ClicksToFever)`, 피버 중에는 `ToPercent(RemainingTime, Duration)`을 쓴다.
  - `FeverManager : SingletonBehaviour<FeverManager>`가 `Fever`를 들고 상태를 바꾸는 유일한 입구가 된다. 바깥에는 `IReadOnlyFever Fever`로 읽기만 내어 준다.
- **Alternatives**
  - **B안: 불변 상태 + 순수 규칙** (`FeverState` 값 + static `FeverRules`): 입력 상태와 출력 상태만 비교하면 되어 테스트가 가장 쉽다. 하지만 규칙을 데이터와 떼어 static에 두는 모양이 프로젝트에 없고, 배율과 비율을 Manager가 규칙을 대신 불러 내어 주는 코드가 늘어난다. 테스트 쉬움의 차이는 절충안(static `ToPercent`)으로 대부분 메웠다.
  - **C안: 서비스 약속** (`IFeverService` / `LocalFeverService`): 판정을 갈아 끼우기 쉽다. 하지만 매 프레임 `Tick`을 서버에 맡길 수 없어 그 장점을 쓸 데가 없다. 저장하지 않는 기능의 `5.Repository`에 규칙이 들어가 `outgame.md`의 "Repository는 규칙을 갖지 않는다"와도 부딪힌다.
- **Consequences**
  - (+) `Upgrade`·`Attendance`와 모양이 같아 Manager, 이벤트, 화면 코드를 기존 그대로 따라 짤 수 있다.
  - (+) `new Fever(rule)`로 시간과 저장 없이 모든 경계를 EditMode로 확인할 수 있다.
  - (−) 인게임 폴더 안에 계층 폴더(`3.Manager`, `4.Domain`)가 처음 생긴다. 구현할 때 `ingame.md`의 공격 흐름과 스크립트 폴더 표에 피버를 더해야 한다.
  - (−) 나중에 저장이 필요해지면 `Fever`를 복원하는 생성자와 `IFeverRepository`를 더해야 한다.

### ADR-002. 배율 곱하기와 게이지 채우기를 `Capybara.Hit` 한 곳에서 한다

- **Context**
  - 수동 공격은 `Clicker`가, 자동 공격은 `AutoClicker`가 `UpgradeManager`의 파워로 `ClickInfo`를 만든다.
  - `ingame.md`에 따르면 골드를 바꾸는 곳은 `Capybara.Hit` 하나다. 대미지 숫자도 `ClickInfo.Damage`를 그대로 보여 준다.
  - `outgame.md`: Manager끼리 서로 부르지 않는다. 인게임은 아웃게임을 Manager로만 읽고 바꾼다.
- **Decision**
  - `Capybara.Hit(clickInfo)`가 `FeverManager.Instance.Fever.DamageMultiplier`를 읽는다. 그 배율을 곱해 `new ClickInfo(clickInfo.Damage × 배율, clickInfo.HitPosition, clickInfo.ClickType)`를 만든 뒤, 골드와 피드백에는 새 `ClickInfo`를 쓴다.
  - 같은 `Hit` 안에서 `clickInfo.ClickType == ClickType.Manul`이면 `FeverManager.Instance.AddClick()`을 부른다.
  - `FeverManager.Instance`가 `null`이면 배율 1로 보고 클릭도 알리지 않는다. 게임은 멈추지 않는다.
  - `Clicker`, `AutoClicker`, `UpgradeManager`, 피드백 코드는 고치지 않는다.
- **Alternatives**
  - **공격을 만드는 곳에서 곱함** (`Clicker`·`AutoClicker`): 피버 코드가 세 파일로 흩어지고, 공격하는 쪽이 늘면 곱하기를 빠뜨리기 쉽다.
  - **`UpgradeManager.ClickPower/AutoPower`에 배율을 넣음**: `UpgradeManager`가 `FeverManager`를 부르게 되어 Manager끼리 부르지 않는다는 규칙을 어긴다.
- **Consequences**
  - (+) 피버가 골드와 화면에 닿는 곳이 하나라 찾기 쉽고 빠뜨릴 곳이 없다.
  - (+) 대미지 숫자와 골드가 늘 같은 값이다.
  - (−) `ClickInfo.Damage`는 `Hit`에 들어오기 전에는 배율을 곱하기 전 값, 피드백에서는 곱한 뒤 값이 된다. `ingame.md`에 이 차이를 적어야 한다.

### ADR-003. 대미지를 먼저 계산하고 게이지를 나중에 채운다 (30번째 클릭은 1배)

- **Context**: 게이지를 가득 채우는 클릭에 배율을 적용할지에 따라 `Hit` 안의 순서가 달라진다.
- **Decision**: `Capybara.Hit`의 순서는 ① 지금 배율 읽기 → ② 곱한 `ClickInfo` 만들기 → ③ `CurrencyManager.Add` → ④ `FeedbackContainer.PlayAll` → ⑤ 수동이면 `FeverManager.AddClick()`이다. 30번째 클릭은 1배이고, 피버는 ⑤에서 시작된다.
- **Alternatives**
  - **채우고 나서 계산** (30번째 클릭부터 2배): 피버를 시작하게 만든 클릭이 바로 보상을 받는다. 하지만 "채우기 → 시작 → 배율 계산"이 섞여 순서 규칙이 복잡해지고, 인터뷰에서 고르지 않았다.
- **Consequences**
  - (+) 한 번의 공격 안에서 배율이 바뀌지 않아 대미지 숫자와 골드가 늘 같다.
  - (−) 30번째 클릭에는 2배 효과가 보이지 않는다. 배너는 그 클릭 직후 바로 켜진다.

### ADR-004. 피버 상태를 저장하지 않는다

- **Context**
  - 다른 기능은 계정별 PlayerPrefs에 저장한다. 하지만 피버 상태는 클릭 30번과 8초 정도로 짧고, 정의서에도 저장 요구가 없다.
  - 저장하면 깨진 값, 계정 전환, 꺼져 있던 시간을 셀지 같은 처리가 생긴다.
- **Decision**
  - 저장소 약속, 구현, 저장 키를 만들지 않는다. `FeverManager`가 `Awake`에서 `new Fever(rule)`로 클릭 수 0인 충전 중을 만든다.
  - `FeverManager`는 GameScene의 `---Manager---` 아래에 두어 씬과 함께 사라진다. 씬을 다시 열거나 다른 계정으로 로그인하면 0부터 시작한다.
  - `FeverManager`는 로그인 이메일을 읽지 않는다. 로그인하지 않고 GameScene을 열면 LoginScene으로 넘기는 일은 기존처럼 `UpgradeManager` 등이 맡는다.
- **Alternatives**
  - **클릭 수만 저장**: 쌓은 게이지는 남지만 저장소, 키, 깨진 값 처리가 늘어난다.
  - **클릭 수와 남은 시간 저장**: 피버가 이어지지만, 꺼져 있던 시간과 시계 조작 같은 Edge Case가 많이 생긴다.
- **Consequences**
  - (+) 깨진 데이터와 계정 전환 문제가 생기지 않는다. 규칙 테스트가 저장에 묶이지 않는다.
  - (−) 29번까지 누르고 앱을 끄면 게이지가 사라진다. 이 손해는 받아들였다.

### ADR-005. 게임 시간(`Time.deltaTime`) 기준으로 세고, 지난 시간을 인자로 넣어 준다

- **Context**
  - 피버 지속 시간 8초를 무엇으로 셀지 정해야 한다. 앱이 백그라운드에 가면 `Update`가 멈춘다.
  - 경계(7.99초와 8초)를 EditMode로 확인해야 한다.
- **Decision**
  - `Fever.Tick(float deltaTime)`은 피버 중일 때만 `RemainingTime`에서 `deltaTime`을 뺀다. 0 이하가 되면 `RemainingTime = 0`, `ClickCount = 0`인 충전 중으로 바꾼다. 넘친 시간은 버린다.
  - `deltaTime ≤ 0`이거나 충전 중이면 아무것도 바꾸지 않고 `false`를 돌려준다.
  - `FeverManager.Update`가 `Time.deltaTime`을 넘긴다. Domain은 `Time`을 읽지 않는다.
- **Alternatives**
  - **실제 시간 기준** (끝나는 시각을 기록): "8초"가 실제 8초가 된다. 하지만 시계를 주입해야 하고, 기기 시계 조작을 다뤄야 하며, 저장하지 않는 상태에는 이득이 작다.
- **Consequences**
  - (+) 백그라운드나 일시정지 동안 피버 시간을 손해 보지 않는다.
  - (+) 테스트는 `Tick(7.99f)`, `Tick(8f)`처럼 시간을 넣기만 하면 된다.
  - (−) `Time.timeScale`을 바꾸면 피버 시간도 함께 바뀐다. 지금은 `timeScale`을 쓰지 않는다.

### ADR-006. 변경 이벤트 하나를 피버 중 매 프레임 낸다

- **Context**
  - `outgame.md`: 화면은 `Update`에서 값을 읽지 않고 이벤트가 올 때만 다시 그린다.
  - 피버 중 남은 시간은 매 프레임 바뀐다. 정의서에는 시작·끝 전용 연출이 없다.
- **Decision**
  - `FeverManager`는 `event Action<IReadOnlyFever> OnFeverChanged` 하나만 둔다.
  - `AddClick()`: `_fever.AddClick()`이 `true`이면 이벤트를 낸다. 클릭 수가 늘 때와 피버가 시작될 때 모두다.
  - `Update()`: `_fever.Tick(Time.deltaTime)`이 `true`이면 이벤트를 낸다. 피버 중 매 프레임, 그리고 끝나는 프레임이다.
  - `UI_FeverGauge`는 `Start`에서 현재 상태로 한 번 그리고 구독한다. `OnDestroy`에서 `FeverManager.Instance`가 `null`이 아닐 때만 해제한다.
- **Alternatives**
  - **이벤트 셋** (`OnGaugeChanged`, `OnFeverStarted`, `OnFeverEnded`): 시작·끝 연출을 붙이기 쉽다. 하지만 구독과 해제가 셋이 되고 이벤트 사이 순서를 정해야 한다. 지금은 그런 연출이 없다.
  - **화면이 피버 중에만 `Update`에서 읽기**: 이벤트 수는 줄지만 화면 규칙을 어긴다.
  - **화면이 스스로 8초 연출을 돌림**: 시간 계산이 두 곳에 생겨 어긋날 수 있다.
- **Consequences**
  - (+) `UI_Currency`, `UI_UpgradeItem`과 같은 "받으면 전부 다시 그리기" 화면 코드가 된다.
  - (−) 피버 중에는 매 프레임 `Image` 하나와 TMP 하나를 갱신한다. 부담은 작다고 보고 받아들였다.
  - (−) 나중에 시작·끝 연출이 생기면 화면이 이전 `IsActive`를 기억해 비교하거나, 이벤트를 더해야 한다.

### ADR-007. `FeverManager`가 공격보다 먼저 돌도록 실행 순서를 고정한다

- **Context**: Unity는 `FeverManager.Update`와 `Clicker`·`AutoClicker`의 `Update` 중 무엇이 먼저 도는지 보장하지 않는다. 그래서 피버가 끝나는 프레임의 공격 배율이 그때그때 달라질 수 있다.
- **Decision**: `FeverManager` 클래스에 `[DefaultExecutionOrder(-100)]`을 붙인다. 남은 시간이 0이 되는 프레임에는 피버가 먼저 끝나므로 그 프레임의 공격은 언제나 1배다.
- **Alternatives**
  - **순서를 정하지 않음**: 코드는 가장 적지만, 한 프레임 차이로 결과가 매번 달라질 수 있다.
  - **Project Settings의 Script Execution Order에 등록**: 같은 효과지만 설정이 코드 밖에 있어 놓치기 쉽다.
- **Consequences**
  - (+) "끝난 뒤에는 1배" 규칙이 Play에서도 테스트와 똑같이 나온다.
  - (−) 다른 스크립트가 같은 순서 값을 쓰면 서로의 순서는 다시 보장되지 않는다. 지금은 `DefaultExecutionOrder`를 쓰는 곳이 없다.

### ADR-008. 기획 값을 클릭 수 단위로 ScriptableObject에 두고, 값 객체가 검사한다

- **Context**
  - `outgame.md`: 숫자는 `07_Data`의 ScriptableObject에서 읽고, 잘못된 값은 Manager가 시작할 때 예외로 알린다.
  - 출석은 SO가 데이터만 들고, Domain의 static `Validate`가 오류를 모두 모아 예외 하나로 알린다.
  - 정의서는 "몇 번 눌러야 차는지"로 적혀 있다.
- **Decision**
  - `FeverTableSO`(`[CreateAssetMenu]`, `Assets/07_Data/FeverTable.asset`)는 `_clicksToFever`(int, 30), `_duration`(float, 8), `_damageMultiplier`(double, 2)를 들고 읽기 프로퍼티만 내어 준다.
  - 값 객체 `FeverRule`(readonly struct)이 세 값을 든다.
    - `static IReadOnlyList<string> Validate(int clicksToFever, float duration, double damageMultiplier)`: 0 이하인 항목을 모두 적어 돌려준다.
    - 생성자는 `Validate`에 걸리는 값이 있으면 모두 이어 붙인 `ArgumentException` 하나를 던진다.
  - `FeverManager.Awake`
    - `_table`이 연결되지 않았으면 `InvalidOperationException`을 던진다.
    - 연결됐으면 `new FeverRule(...)`로 검사하고, 통과하면 `new Fever(rule)`을 만든다.
  - `DamageMultiplier`가 0 초과 1 미만이어도 막지 않는다.
- **Alternatives**
  - **클릭 한 번에 차는 비율(%)**: 조정하기는 편하지만 몇 번째 클릭에서 차는지 한눈에 보이지 않고, 소수 오차가 생긴다.
  - **코드 상수로 둠**: 기획자가 바꿀 수 없고, `outgame.md` 규칙을 어긴다.
- **Consequences**
  - (+) 정수로 세어 정확히 30번째 클릭에서 피버가 시작된다.
  - (+) 표 검사가 순수 함수라 EditMode로 확인할 수 있다.
  - (−) 클릭당 % 같은 다른 단위로 바꾸려면 Domain을 고쳐야 한다.

### ADR-009. `UI_FeverGauge`를 HUD 프리팹 안에 중첩한다

- **Context**
  - `UI_FeverGauge` 프리팹은 이미 있지만 Canvas가 없고, HUD에도 GameScene에도 놓여 있지 않다.
  - 출석 버튼과 `RedDot`은 HUD 안에 있다. CLAUDE.md는 UI를 코드로 만들지 않고 프리팹과 자식 이름을 그대로 쓰라고 한다.
- **Decision**
  - `HUD` 프리팹 안, `TopBar` 바로 아래(카피바라 위)에 `UI_FeverGauge`를 중첩 프리팹으로 넣는다. 구현 이슈 안에서 Claude가 Unity Editor(MCP)로 넣고, 사람이 Play로 위치를 확인한다.
  - `UI_FeverGauge` 루트에 `UI_FeverGauge` 스크립트를 붙이고, 아래를 `[SerializeField]`로 연결한다.
    - `_fill`: `Gauge/Fill`의 `Image`
    - `_percentText`: `Gauge/Percent`의 `TMP_Text`
    - `_banner`: `Banner` GameObject
    - `_chargingSprite`: `Main_FeverGaugeFill`
    - `_feverSprite`: `FeverGaugeFill_Fever`
  - 그리기: `_fill.sprite`는 `IsActive`에 따라 바꾸고, `_fill.fillAmount = GaugeRatio`, `_percentText.text = $"{GaugePercent}%"`, `_banner.SetActive(IsActive)`로 둔다.
- **Alternatives**
  - **GameScene `---UI---` 아래에 HUD와 나란히 놓기**: HUD를 고치지 않지만 Canvas와 Canvas Scaler가 하나 더 생긴다.
  - **사람이 Editor에서 직접 놓기**: 이 경우 이슈의 선행 조건이 된다. 프리팹이 이미 있어 넣고 연결하는 일만 남았으므로 고르지 않았다.
- **Consequences**
  - (+) HUD의 Canvas(1080×2400)를 그대로 써서 다른 HUD 요소와 같은 기준으로 배치된다.
  - (−) HUD 프리팹이 바뀐다. 커밋은 스크립트(`feat`)와 프리팹 적용(`asset`)으로 나눈다.

## 4. Out of Scope

### 인터뷰에서 고르지 않은 안

- 오리의 자동 공격으로 게이지 채우기
- 수동 공격만 2배 (자동은 1배)
- 피버 중 게이지를 가득 찬 채 유지
- 피버 중 클릭으로 남은 시간 연장
- 쉬면 게이지가 줄거나 0이 되는 규칙
- 클릭당 % 단위의 충전 값
- 30번째 클릭부터 2배
- 피버 상태 저장 (클릭 수, 남은 시간 모두)
- 실제 시간 기준 피버 (백그라운드 동안에도 시간이 흐름)

### 인터뷰에서 범위 밖으로 정한 것

- 피버 시작·끝 전용 이벤트(`OnFeverStarted`/`OnFeverEnded`)
- 배너 등장·퇴장 연출 (배너는 켜고 끄기만 한다)
- 배너 문구를 코드나 표에서 바꾸기 (프리팹의 「FEVER MODE」를 그대로 쓴다)

### CLAUDE.md 「만들지 않는 것」과 맞닿는 것

- 광고 시청이나 결제로 피버 바로 시작, 피버 시간 늘리기 (상점·결제·광고)
- 동료가 주는 피버 효과 (동료 3종과 동료 탭)
- 피버 횟수 퀘스트, 피버 기록 통계 (룰렛·퀘스트, 통계 화면)
- 피버 중 보너스 카피바라 등장 (보너스 카피바라)

### 기획 과정에서 더해 확정한 것

- 피버 시간, 배율, 필요 클릭 수를 올리는 업그레이드
- 피버 전용 BGM·효과음, 배경색 변경, 카메라 연출 같은 추가 연출
- 피버 중 대미지 숫자의 색이나 크기 바꾸기
- 여러 단계 피버(1단계, 2단계 …)나 콤보
- 피버 중 오리 공격 간격 줄이기
- 피버로 젬 주기
- 게임 서버에서 피버 판정하기

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 피버 | 게이지가 가득 찬 뒤 정해진 시간 동안 대미지가 배율만큼 늘어나는 상태와 그 기능 전체 | `Fever`, `FeverManager` |
| 피버 게이지 | 충전 중에는 쌓인 클릭 비율, 피버 중에는 남은 시간 비율을 보여 주는 막대 | `UI_FeverGauge` (`Fill`, `Percent`) |
| 충전 중 | 피버가 아닌 상태. 수동 클릭을 센다 | `Fever.IsActive == false` |
| 피버 중 | 남은 시간이 0보다 큰 상태 | `Fever.IsActive == true` |
| 필요 클릭 수 | 피버까지 필요한 수동 클릭 수 | `ClicksToFever` |
| 지속 시간 | 피버가 이어지는 초 | `Duration` |
| 대미지 배율 | 피버 중 대미지에 곱하는 값 | `DamageMultiplier` |
| 배너 | 피버 중에만 켜지는 「FEVER MODE」 띠 | `UI_FeverGauge/Banner` |
| 카피바라 | 누르는 대상 | `Capybara` |
| 수동 공격·자동 공격 | 플레이어의 클릭과 오리의 공격 | `ClickType.Manul`, `ClickType.Auto` |
| 클릭 파워·자동 파워 | 배율을 곱하기 전의 대미지 | `ClickPower`, `AutoPower` |
| 골드 | 공격으로 버는 재화 | `CurrencyType.Gold` |

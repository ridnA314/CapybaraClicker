# 피버 모드 이슈 분해

- 기준 문서: [prd.md](prd.md), [spec.md](spec.md)
- 수직 슬라이싱 원칙으로 나눴다. 각 이슈는 UI부터 Domain·기획 값까지 필요한 계층을 함께 만들어, 이슈 하나만 끝내도 화면에서 보여 줄 수 있는 동작이 생긴다.
- 이슈는 앞 이슈의 결과를 쓰는 순서로 놓았다. 위에서부터 차례로 진행한다.
- 완료 조건은 Given-When-Then 형식이며 두 종류로 나눈다.
  - **EditMode 테스트**: `Assets/01_Script/Tests/Editor/Fever/`의 테스트로 확인한다. `4.Domain`을 고친 뒤에는 EditMode 테스트가 모두 통과해야 끝난 것이다.
  - **Play로 확인**: EditMode 테스트로 확인할 수 없어서 Unity Editor의 Play로 확인한다.
- 피버는 저장하지 않으므로 PlayerPrefs를 고쳐 상황을 만들 일은 없다. 30번 누르기가 번거로우면 Play 중에만 `FeverTable`의 `ClicksToFever`를 작게 바꿔 확인하고, 확인 뒤에는 30으로 되돌린다.
- 코드 자리는 `Assets/01_Script/InGame/Fever/3.Manager`, `InGame/Fever/4.Domain`, `Assets/01_Script/UI/Fever`이다. `2.UseCase`, `5.Repository`는 만들지 않는다.

## 진행 순서

| # | 이슈 | 보여 줄 수 있는 동작 | 앞 이슈에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 수동 클릭으로 피버 게이지 채우기 | 카피바라를 누를 때마다 HUD의 게이지와 %가 오른다. 오리 공격으로는 오르지 않는다 | - |
| 2 | 30번째 클릭에서 피버 시작 | 게이지가 가득 차면 「FEVER MODE」 배너가 켜지고 게이지가 피버 색 100%가 된다 | 1의 `Fever`, `FeverManager`, `UI_FeverGauge` |
| 3 | 피버 중 대미지 2배 | 피버 중 수동·자동 공격의 골드와 대미지 숫자가 2배가 된다 | 2의 피버 상태(`IsActive`) |
| 4 | 8초 뒤 피버 끝과 다시 충전 | 피버 중 게이지가 8초 동안 줄고, 끝나면 배너가 꺼지고 0%부터 다시 찬다 | 2의 피버 시작, 3의 배율 |
| 5 | 잘못된 기획 값과 빠진 Manager 막기 | 표 값이 잘못되면 시작할 때 Console에 예외가 남고, `FeverManager`가 없어도 게임이 1배로 돈다 | 1~4의 `FeverRule`, `FeverManager`, `Capybara.Hit` |

---

## 이슈 1. 수동 클릭으로 피버 게이지 채우기

### 설명
HUD의 상단 바 아래에 피버 게이지가 보이고, 카피바라를 직접 누를 때마다 `Fill`이 1/30씩 차고 `Percent`가 정수 %로 오른다. 오리의 자동 공격으로는 오르지 않는다. 이 이슈에서는 30번째 클릭에서 일어나는 일(피버 시작)을 다루지 않는다. 29번까지만 확인한다.

**만드는 것**
- **Domain** (`InGame/Fever/4.Domain`)
  - `FeverRule` (readonly struct): `ClicksToFever`(int), `Duration`(float), `DamageMultiplier`(double)를 든다. 세 값을 이 이슈에서 모두 만든다. 그래야 생성자 모양이 뒤 이슈에서 바뀌지 않는다. 값 검사는 이슈 5에서 한다.
  - `IReadOnlyFever`: `ClickCount`, `GaugeRatio`, `GaugePercent`.
  - `Fever : IReadOnlyFever`: `new Fever(FeverRule rule)`은 클릭 수 0. `bool AddClick()`은 클릭 수를 1 늘리고 `true`를 돌려준다.
  - `Fever.ToPercent(int value, int max)`: static. `value × 100 / max`를 정수 나눗셈으로 계산하고 0~100으로 자른다.
  - `FeverTableSO`: `[CreateAssetMenu]`. `_clicksToFever`, `_duration`, `_damageMultiplier`를 들고 읽기 프로퍼티만 내어 준다.
- **Manager** (`InGame/Fever/3.Manager`): `FeverManager : SingletonBehaviour<FeverManager>`
  - `[SerializeField] private FeverTableSO _table`
  - `Awake`: `base.Awake()` 뒤에 표의 값으로 `new Fever(new FeverRule(...))`을 만든다.
  - `IReadOnlyFever Fever`, `event Action<IReadOnlyFever> OnFeverChanged`
  - `AddClick()`: `_fever.AddClick()`이 `true`이면 이벤트를 낸다.
- **InGame**: `Capybara.Hit`에서 골드와 피드백 뒤에, `clickInfo.ClickType == ClickType.Manul`이면 `FeverManager.Instance.AddClick()`을 부른다.
- **UI** (`UI/Fever`): `UI_FeverGauge`
  - `[SerializeField]`: `_fill`(`Gauge/Fill`의 `Image`), `_percentText`(`Gauge/Percent`의 `TMP_Text`).
  - `Start`: 현재 상태로 한 번 그리고 `OnFeverChanged`를 구독한다. `OnDestroy`: `FeverManager.Instance`가 `null`이 아닐 때 해제한다.
  - 그리기: `_fill.fillAmount = GaugeRatio`, `_percentText.text = $"{GaugePercent}%"`.
- **씬·프리팹 / Data**
  - `Assets/07_Data/FeverTable.asset`: `ClicksToFever` 30, `Duration` 8, `DamageMultiplier` 2.
  - GameScene `---Manager---` 아래에 `FeverManager` 오브젝트를 두고 `FeverTable`을 연결한다.
  - Claude가 Unity Editor(MCP)로 `HUD` 프리팹 안, `TopBar` 바로 아래에 `UI_FeverGauge`를 중첩 프리팹으로 넣는다. 루트에 `UI_FeverGauge` 스크립트를 붙이고 `Gauge/Fill`, `Gauge/Percent`를 연결한다.
- **문서**: `.claude/rules/ingame.md`의 공격 흐름에 `Capybara.Hit → FeverManager.AddClick`(수동만)을, 스크립트 폴더 표에 `01_Script/InGame/Fever`를 더한다.

### 완료 조건

**EditMode 테스트**
- Given 규칙 (30, 8, 2)로 새로 만든 피버, When 상태를 읽으면, Then 클릭 수 0, `GaugeRatio` 0, `GaugePercent` 0이다.
- Given 새로 만든 피버, When `AddClick()`을 한 번 하면, Then `true`를 돌려주고 클릭 수가 1이다.
- Given 새로 만든 피버, When `AddClick()`을 15번 하면, Then `GaugeRatio`는 0.5, `GaugePercent`는 50이다.
- Given 새로 만든 피버, When `AddClick()`을 29번 하면, Then 클릭 수 29, `GaugePercent` 96이다.
- Given `ToPercent`, When `(29, 30)`, `(0, 30)`, `(30, 30)`을 넣으면, Then 96, 0, 100이다.
- Given `ToPercent`, When `(3, 10)`을 넣으면, Then 30이다 (29가 아니다).
- Given `ToPercent`, When `(-1, 30)`, `(31, 30)`을 넣으면, Then 0, 100이다.

**Play로 확인**
- Given 로그인한 뒤 GameScene, When 화면을 보면, Then 상단 바 바로 아래, 카피바라 위에 피버 게이지가 비어 있고 `0%`가 보인다.
- Given GameScene, When 카피바라를 한 번 누르면, Then 게이지가 조금 차고 `Percent`가 `3%`가 된다.
- Given GameScene, When 카피바라를 15번 누르면, Then 게이지가 절반 차고 `50%`가 보인다.
- Given GameScene, When 카피바라를 누르지 않고 오리가 몇 번 공격할 때까지 기다리면, Then 골드는 오르지만 게이지와 `Percent`는 그대로다.
- Given GameScene, When 카피바라 밖의 빈 곳을 누르면, Then 게이지가 오르지 않는다.
- Given 게이지가 반쯤 찬 상태, When 한참 기다리면, Then 게이지가 줄지 않는다.
- Given 세로 화면(1080×2400) Game 뷰, When 게이지를 보면, Then 상단 바와 카피바라에 겹치지 않는다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 이슈 2. 30번째 클릭에서 피버 시작

### 설명
수동 클릭이 30번이 되는 순간 피버가 시작된다. 「FEVER MODE」 배너가 켜지고, `Fill`이 피버용 스프라이트로 바뀌어 100%가 된다. 피버 중의 클릭은 게이지를 바꾸지 않는다. 이 이슈에서는 아직 대미지가 2배가 되지 않고, 피버가 끝나지도 않는다(이슈 3, 4).

**만드는 것**
- **Domain**
  - `Fever`에 `RemainingTime`(float, `private set`)과 `IsActive`(`RemainingTime > 0`)를 더하고 `IReadOnlyFever`에도 더한다.
  - `AddClick()`: 피버 중이면 아무것도 바꾸지 않고 `false`를 돌려준다. 클릭 수가 `ClicksToFever`에 닿으면 클릭 수 0, `RemainingTime = Duration`으로 피버를 시작하고 `true`를 돌려준다.
  - `GaugeRatio`·`GaugePercent`: 피버 중에는 `RemainingTime / Duration`과 `ToPercent(RemainingTime, Duration)`을 쓴다.
  - `Fever.ToPercent(float value, float max)`: static. 정수로 버리고 0~100으로 자른다.
- **Manager**: 바꿀 것 없음. `AddClick()`이 `true`일 때 이벤트를 내므로 피버 시작도 그대로 알린다.
- **UI**: `UI_FeverGauge`에 `_banner`(`Banner` GameObject), `_chargingSprite`(`Main_FeverGaugeFill`), `_feverSprite`(`FeverGaugeFill_Fever`)를 더한다. `_fill.sprite`는 `IsActive`에 따라 바꾸고, `_banner.SetActive(IsActive)`로 켜고 끈다.
- **씬·프리팹**: HUD 안 `UI_FeverGauge`의 새 칸 세 개를 연결한다.

### 완료 조건

**EditMode 테스트**
- Given 새로 만든 피버, When 상태를 읽으면, Then `IsActive`가 `false`이고 `RemainingTime`이 0이다.
- Given 새로 만든 피버, When `AddClick()`을 30번 하면, Then `IsActive`가 `true`이고 클릭 수 0, `RemainingTime` 8, `GaugePercent` 100이다.
- Given 피버 중인 피버, When `AddClick()`을 하면, Then `false`를 돌려주고 클릭 수와 `RemainingTime`이 바뀌지 않는다.
- Given `ToPercent`, When `(6f, 8f)`, `(0f, 8f)`, `(-1f, 8f)`, `(9f, 8f)`를 넣으면, Then 75, 0, 0, 100이다.

**Play로 확인**
- Given 29번 누른 GameScene, When 카피바라를 한 번 더 누르면, Then 「FEVER MODE」 배너가 켜지고 `Fill`이 피버용 스프라이트로 가득 차며 `100%`가 보인다.
- Given 피버가 시작된 상태, When 카피바라를 여러 번 누르면, Then 게이지와 `100%`가 바뀌지 않는다.
- Given 29번 누른 상태, When 화면을 보면, Then 배너가 꺼져 있고 `Fill`은 원래 스프라이트다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 이슈 3. 피버 중 대미지 2배

### 설명
피버 중에는 수동 공격과 오리의 자동 공격 모두 그 순간 파워의 2배만큼 골드가 오르고, 대미지 숫자도 2배 값으로 뜬다. 30번째 클릭 자체는 1배다. 이 이슈에서는 피버가 아직 끝나지 않으므로, 확인하려면 Play를 다시 시작한다.

**만드는 것**
- **Domain**: `Fever.DamageMultiplier`를 더하고 `IReadOnlyFever`에도 더한다. 충전 중에는 1, 피버 중에는 `rule.DamageMultiplier`를 돌려준다.
- **InGame**: `Capybara.Hit`의 순서를 아래로 바꾼다.
  1. `FeverManager.Instance.Fever.DamageMultiplier`를 읽는다.
  2. `new ClickInfo(clickInfo.Damage × 배율, clickInfo.HitPosition, clickInfo.ClickType)`를 만든다.
  3. 새 `ClickInfo`로 `CurrencyManager.Add`를 부른다.
  4. 새 `ClickInfo`로 `FeedbackContainer.PlayAll`을 부른다.
  5. 수동이면 `FeverManager.Instance.AddClick()`을 부른다.
- **UI / 씬·프리팹 / Data**: 바꿀 것 없음.
- **문서**: `.claude/rules/ingame.md`에 적는다. `ClickInfo.Damage`는 `Hit`에 들어오기 전에는 배율을 곱하기 전 값이고, 골드와 피드백에는 피버 배율을 곱한 값이 쓰인다.

### 완료 조건

**EditMode 테스트**
- Given 새로 만든 피버, When `DamageMultiplier`를 읽으면, Then 1이다.
- Given `AddClick()`을 30번 한 피버, When `DamageMultiplier`를 읽으면, Then 2다.
- Given 규칙 (30, 8, 0.5)로 만들어 피버를 시작한 피버, When `DamageMultiplier`를 읽으면, Then 0.5다.

**Play로 확인**
- Given 29번 누른 GameScene, When 30번째로 누르면, Then 그 클릭의 대미지 숫자와 오른 골드는 클릭 파워의 1배다.
- Given 피버가 시작된 상태, When 카피바라를 누르면, Then 대미지 숫자가 클릭 파워의 2배로 뜨고 골드도 그만큼 오른다.
- Given 피버가 시작된 상태, When 오리가 공격하면, Then 대미지 숫자가 자동 파워의 2배로 뜨고 골드도 그만큼 오른다.
- Given 피버가 시작된 상태, When 업그레이드를 하나 사고 카피바라를 누르면, Then 대미지 숫자가 새 클릭 파워의 2배다.
- Given 피버 전 충전 중, When 카피바라를 누르면, Then 대미지 숫자가 클릭 파워 그대로다.
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 이슈 4. 8초 뒤 피버 끝과 다시 충전

### 설명
피버가 시작되면 게이지와 `Percent`가 8초 동안 100%에서 0%로 줄어든다. 8초가 지나면 배너가 꺼지고, `Fill`이 원래 스프라이트로 돌아와 0%가 되며, 공격은 다시 1배가 된다. 그 뒤 수동 클릭으로 다시 찬다. 피버가 끝나는 프레임의 공격은 언제나 1배다.

**만드는 것**
- **Domain**: `Fever.Tick(float deltaTime)`
  - `deltaTime ≤ 0`이거나 충전 중이면 아무것도 바꾸지 않고 `false`를 돌려준다.
  - 피버 중이면 `RemainingTime`을 `deltaTime`만큼 줄이고 `true`를 돌려준다. 0 이하가 되면 `RemainingTime = 0`, `ClickCount = 0`인 충전 중으로 바꾼다. 넘친 시간은 버린다.
- **Manager**: `FeverManager`
  - 클래스에 `[DefaultExecutionOrder(-100)]`을 붙인다.
  - `private void Update()`: `_fever.Tick(Time.deltaTime)`이 `true`이면 `OnFeverChanged`를 낸다.
- **UI**: 바꿀 것 없음. 매 프레임 오는 이벤트로 그대로 다시 그린다.
- **씬·프리팹 / Data**: 바꿀 것 없음.

### 완료 조건

**EditMode 테스트**
- Given 피버를 시작한 피버, When `Tick(2f)`를 하면, Then `true`를 돌려주고 `RemainingTime` 6, `GaugeRatio` 0.75, `GaugePercent` 75다.
- Given 피버를 시작한 피버, When `Tick(7.99f)`를 하면, Then 아직 `IsActive`가 `true`다.
- Given 피버를 시작한 피버, When `Tick(8f)`를 하면, Then `IsActive`가 `false`이고 클릭 수 0, `DamageMultiplier` 1, `GaugePercent` 0이다.
- Given 피버를 시작한 피버, When `Tick(100f)`를 한 뒤 `AddClick()`을 하면, Then 충전 중이고 클릭 수가 1이다.
- Given 클릭 10번 한 충전 중 피버, When `Tick(5f)`를 하면, Then `false`를 돌려주고 클릭 수가 10이다.
- Given 피버를 시작한 피버, When `Tick(0f)`와 `Tick(-1f)`를 하면, Then 둘 다 `false`를 돌려주고 `RemainingTime`이 8이다.
- Given 피버가 끝난 피버, When `AddClick()`을 30번 하면, Then 다시 피버가 시작된다.

**Play로 확인**
- Given 피버가 시작된 GameScene, When 지켜보면, Then 게이지와 `Percent`가 약 8초 동안 `100%`에서 `0%`로 줄어든다.
- Given 피버가 시작된 GameScene, When 약 8초가 지나면, Then 배너가 꺼지고 `Fill`이 원래 스프라이트로 바뀌며 `0%`가 된다.
- Given 피버가 끝난 상태, When 카피바라를 누르면, Then 대미지 숫자가 클릭 파워 그대로이고 게이지가 `3%`가 된다.
- Given 피버 중, When Editor의 Pause를 눌러 몇 초 기다렸다가 다시 풀면, Then 남은 게이지가 멈췄던 자리에서 이어서 줄어든다.
- Given 피버 중 앱을 백그라운드로 보냈다가 돌아온 상태, When 게이지를 보면, Then 내려가기 전의 남은 시간에서 이어서 줄어든다 (기기 빌드에서 확인).
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

---

## 이슈 5. 잘못된 기획 값과 빠진 Manager 막기

### 설명
`FeverTable`의 값이 0 이하이거나 표가 연결되지 않으면, `FeverManager`가 시작할 때 무엇이 잘못됐는지 적힌 예외를 Console에 남긴다. 배율이 1보다 작은 값은 막지 않는다. 씬에 `FeverManager`가 없어도 카피바라 공격은 1배로 돌고 오류가 나지 않는다.

**만드는 것**
- **Domain**: `FeverRule`
  - `static IReadOnlyList<string> Validate(int clicksToFever, float duration, double damageMultiplier)`: 0 이하인 항목을 모두 적어 돌려준다.
  - 생성자: `Validate`에 걸리는 값이 있으면 모두 이어 붙인 `ArgumentException` 하나를 던진다.
- **Manager**: `FeverManager.Awake`에서 `_table`이 `null`이면 `InvalidOperationException`을 던진다.
- **InGame**: `Capybara.Hit`에서 `FeverManager.Instance`가 `null`이면 배율 1로 보고 `AddClick()`을 부르지 않는다.
- **UI**: `UI_FeverGauge`의 `Start`에서 `FeverManager.Instance`가 `null`이면 그리지도 구독하지도 않는다 (가정).
- **씬·프리팹 / Data**: 바꿀 것 없음.

### 완료 조건

**EditMode 테스트**
- Given 값 (30, 8, 2), When `FeverRule.Validate`를 부르면, Then 빈 목록이다.
- Given 값 (0, 8, 2), When `Validate`를 부르면, Then `ClicksToFever` 하나만 알린다.
- Given 값 (0, 0, 0), When `Validate`를 부르면, Then 세 항목을 모두 알린다.
- Given 값 (30, -1, 2), When `FeverRule`을 만들면, Then `ArgumentException`이 나고 메시지에 `Duration`이 들어 있다.
- Given 값 (30, 8, 0.5), When `Validate`를 부르면, Then 빈 목록이다.
- Given 값 (30, 8, 2), When `FeverRule`을 만들면, Then 세 값을 그대로 돌려준다.

**Play로 확인**
- Given `FeverTable`의 `Duration`을 0으로 바꾼 GameScene, When Play를 누르면, Then Console에 `Duration`이 잘못됐다고 적힌 예외가 남는다. (확인 뒤 8로 되돌린다)
- Given `FeverManager`에 `FeverTable`을 연결하지 않은 GameScene, When Play를 누르면, Then Console에 표가 연결되지 않았다는 예외가 남는다. (확인 뒤 다시 연결한다)
- Given `FeverManager` 오브젝트를 끈 GameScene, When 카피바라를 누르고 오리 공격을 기다리면, Then 골드가 1배로 오르고 Console에 `NullReferenceException`이 없다. (확인 뒤 다시 켠다)
- Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

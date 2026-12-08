# 피버 모드 스펙

카피바라를 직접 30번 누르면 피버 게이지가 가득 차고, 8초 동안 피버 모드가 되어 모든 공격의 대미지가 2배가 된다. 피버가 끝나면 게이지가 비고 다시 충전을 시작한다.

- 원본 기능 정의서: [spec-original.md](spec-original.md)
- 표시 규칙: "(가정)"은 인터뷰에서 따로 답을 받지 않고 문서에 적은 것이다.

## 1. 규칙

### 상태

피버는 두 상태 중 하나다.

| 상태 | 들고 있는 값 | 다음 상태로 |
| --- | --- | --- |
| 충전 중 | 쌓인 클릭 수 (0 ~ `ClicksToFever − 1`) | 클릭 수가 `ClicksToFever`에 닿으면 피버 중이 된다 |
| 피버 중 | 남은 시간 (`Duration`초에서 0초까지) | 남은 시간이 0 이하가 되면 충전 중(클릭 수 0)이 된다 |

### 게이지 채우기
- **수동 클릭(`ClickType.Manul`)만** 게이지를 채운다. 오리의 자동 공격(`ClickType.Auto`)은 채우지 않는다.
- 카피바라에 맞은 수동 클릭 한 번에 클릭 수가 1 늘어난다. 빗나간 누름은 `Capybara.Hit`까지 오지 않으므로 세지 않는다.
- 클릭 수가 `ClicksToFever`(30)에 닿는 순간 피버가 시작된다. 클릭 수는 0이 되고, 남은 시간은 `Duration`(8초)이 된다.
- **피버 중의 클릭은 게이지를 바꾸지 않는다.** 2배만 적용된다.
- 쉬는 동안 게이지는 줄지 않는다. 쌓인 클릭 수는 피버가 시작될 때까지 그대로 남는다.

### 대미지 배율
- 피버 중에는 **수동 공격과 자동 공격 모두** 대미지가 `DamageMultiplier`(2)배가 된다. 충전 중에는 1배다.
- 대미지가 2배가 되면 골드도 2배가 되고, 대미지 숫자(`DamageFloater`)도 2배 값으로 보인다.
- 배율은 공격할 때마다 **그 순간의 파워 × 그 순간의 배율**로 계산한다. 피버 중 업그레이드를 사면 바로 다음 공격부터 새 파워의 2배가 된다.
- **30번째 클릭은 1배다.** 그 클릭의 대미지를 먼저 계산한 다음에 게이지를 채우기 때문이다. 2배는 그다음 공격부터 적용된다.

### 피버 끝
- 피버 중에는 매 프레임 남은 시간이 그 프레임의 `Time.deltaTime`만큼 줄어든다.
- 남은 시간이 0 이하가 되는 프레임에 피버가 끝난다. 그 뒤로 넘치는 시간은 다음으로 넘기지 않는다.
- 끝나면 클릭 수 0인 충전 중이 된다. 다음 수동 클릭부터 바로 다시 센다.

## 2. 기준 (시간·조건)

- 시간은 **게임 시간(`Time.deltaTime`)** 기준이다. 앱이 백그라운드에 있거나 Editor가 일시정지한 동안에는 남은 시간이 줄지 않는다. `Time.timeScale`을 바꾸면 함께 느려지거나 빨라진다 (지금 프로젝트는 `timeScale`을 쓰지 않는다).
- Domain은 `Time`을 직접 읽지 않고 **지난 시간을 인자로 받는다**(`Tick(deltaTime)`). 테스트에서 시간을 넣어 경계를 확인하기 위해서다.
- 피버 중인지는 남은 시간 > 0으로 정한다.
- 남은 시간이 0이 되는 프레임의 공격이 항상 1배가 되도록, `FeverManager`는 `[DefaultExecutionOrder]`로 `Clicker`·`AutoClicker`보다 **먼저** `Update`를 돈다. 값은 `-100`이다.

## 3. 기획 값

| 이름 | 값 | 뜻 |
| --- | --- | --- |
| `ClicksToFever` | 30 | 피버까지 필요한 수동 클릭 수 (정수) |
| `Duration` | 8 | 피버 지속 시간 (초) |
| `DamageMultiplier` | 2 | 피버 중 대미지 배율 |
| 배너 문구 | 「FEVER MODE」 | 프리팹 `Banner/Label`에 들어 있는 글자를 그대로 쓴다 (코드로 바꾸지 않는다) |

- 숫자 세 개는 `Assets/07_Data/FeverTable.asset`에 둔다. 클래스 이름은 `FeverTableSO`다 (가정: 기존 `UpgradeSpecTableSO`, `AttendanceRewardTableSO`와 이름을 맞춤). 코드에 숫자를 넣지 않는다.
- `FeverManager`가 시작할 때 아래 경우를 예외로 알린다 (출석과 같은 방식).
  - 표가 연결되지 않음 → `InvalidOperationException`
  - `ClicksToFever` ≤ 0, `Duration` ≤ 0, `DamageMultiplier` ≤ 0 → 값 객체 `FeverRule`의 생성자가 잘못된 항목을 모두 이어 붙인 `ArgumentException` 하나를 던진다. 검사는 `FeverRule.Validate(...)`(오류 목록을 돌려주는 static 함수)가 한다.
- 값의 타입은 `ClicksToFever` int, `Duration` float, `DamageMultiplier` double이다 (`ClickInfo.Damage`가 double).
- `DamageMultiplier`가 0 초과 1 미만이어도 막지 않는다. 기획 값은 기획자가 정한다.

## 4. 저장

- **저장하지 않는다.** 피버 상태는 `FeverManager`가 메모리에만 들고 있다. 저장소 약속, 구현, 저장 키가 없다.
- 씬을 다시 열거나 로그아웃했다가 다시 로그인하면 클릭 수 0인 충전 중에서 시작한다.
- 저장하지 않으므로 깨진 데이터나 계정별 키 문제는 없다.
- `FeverManager`는 로그인 이메일을 읽지 않는다.

## 5. 처리 순서

### 한 번의 공격 (`Capybara.Hit`)
1. `FeverManager`에서 지금 배율을 읽는다 (충전 중 1, 피버 중 `DamageMultiplier`).
2. 받은 `ClickInfo`의 대미지에 배율을 곱해, 위치와 공격 종류는 같은 새 `ClickInfo`를 만든다.
3. 새 `ClickInfo`의 대미지로 골드를 더한다 (`CurrencyManager.Add`).
4. 새 `ClickInfo`로 피드백을 모두 재생한다 (`FeedbackContainer.PlayAll`).
5. 수동 공격이면 `FeverManager`에 클릭을 알린다. 30번째면 여기서 피버가 시작된다.

- `Clicker`·`AutoClicker`는 지금처럼 `UpgradeManager`의 파워로 `ClickInfo`를 만든다. 고치지 않는다.
- `UpgradeManager`는 피버를 모른다. Manager끼리 부르지 않는다는 규칙을 지킨다.
- 피버를 저장하지 않으므로 도중에 실패해도 되돌릴 저장값이 없다. 골드는 기존처럼 `CurrencyManager`가 저장한다.

### 매 프레임 (`FeverManager.Update`)
1. 피버 중이 아니면 아무것도 하지 않는다.
2. 피버 중이면 `Time.deltaTime`만큼 남은 시간을 줄인다.
3. 바뀐 상태로 `OnFeverChanged`를 낸다. 0 이하가 되었으면 충전 중(클릭 수 0)으로 바꾼 뒤 낸다.

### 이벤트
- `FeverManager.OnFeverChanged(IReadOnlyFever)` **하나**로 모든 변화를 알린다: 클릭 수가 늘 때, 피버가 시작될 때, 피버 중 매 프레임, 피버가 끝날 때.
- 기존 `CurrencyManager.OnCurrencyChanged`, `UpgradeManager.OnUpgradeChanged`와 같은 모양이다.

## 6. 화면 흐름

### 배치
- `UI_FeverGauge` 프리팹을 **HUD 프리팹 안에 중첩 프리팹으로** 넣는다. HUD의 Canvas(1080×2400)를 같이 쓴다.
- 화면 위치는 상단 바(`TopBar`) 바로 아래, 카피바라 위다 (가정). 세로 화면에서 Play로 확인한다.
- 넣고 연결하는 일은 구현 이슈 안에서 Claude가 Unity Editor(MCP)로 하고, 사람이 Play로 위치를 확인한다.
- 코드로 UI를 만들지 않는다. 프리팹과 자식 이름을 그대로 쓴다.

### 프리팹 구조 (이미 있음)
```
UI_FeverGauge
├─ Gauge
│  ├─ Frame    Image  Main_FeverGaugeBg
│  ├─ Fill     Image  Filled·Horizontal (fillAmount 0은 임시 값)
│  ├─ Icon     Image  UI_ic_fever
│  └─ Percent  TMP    "0%" (임시 값)
└─ Banner (꺼져 있음)  Image
   └─ Label    TMP    "FEVER MODE"
```

### 상태별 표시

| 상태 | `Fill` 스프라이트 | `Fill` 양 | `Percent` | `Banner` |
| --- | --- | --- | --- | --- |
| 충전 중 | `Main_FeverGaugeFill` | 클릭 수 / `ClicksToFever` | 클릭 비율 | 꺼짐 |
| 피버 중 | `FeverGaugeFill_Fever` | 남은 시간 / `Duration` | 남은 시간 비율 | 켜짐 |

- `Percent`는 비율 × 100을 **정수로 버려** `{n}%`로 적는다 (예: 29/30 → `96%`, 피버 시작 순간 `100%`, 끝 `0%`). 문자열 모양 `{n}%`는 프리팹의 `0%`에 맞춘 가정이다.
- 두 스프라이트는 UI 스크립트의 `[SerializeField]`로 연결해 상태에 따라 바꿔 끼운다.
- 배너는 `Banner` 오브젝트를 켜고 끄기만 한다. 따로 등장·퇴장 연출은 없다.

### 다시 그리는 시점
- `Start`에서 현재 상태로 한 번 그리고 `OnFeverChanged`를 구독한다. `OnDestroy`에서 해제한다 (Manager가 이미 없으면 `null`을 먼저 본다).
- 그 뒤로는 `OnFeverChanged`가 올 때만 다시 그린다. 화면의 `Update`에서 값을 읽지 않는다. 피버 중에는 Manager가 매 프레임 이벤트를 내므로 게이지가 매 프레임 줄어든다.

## 7. Edge Case

| 상황 | 처리 |
| --- | --- |
| 30번째 수동 클릭 | 그 클릭은 1배다. 클릭 처리가 끝나면서 피버가 시작된다 |
| 30번째 클릭과 같은 프레임의 오리 자동 공격 | 피버가 이미 시작되었으면 2배다 |
| 피버 중 수동 클릭 | 2배가 적용되고 게이지는 바뀌지 않는다 |
| 피버가 끝나는 프레임의 공격 | `FeverManager`가 먼저 돌아 피버를 끝내므로 언제나 1배다 |
| 한 프레임의 `deltaTime`이 남은 시간보다 큼 (렉) | 그 프레임에 피버를 끝낸다. 넘치는 시간은 버린다 |
| 피버가 끝난 바로 다음 수동 클릭 | 클릭 수가 0에서 1이 된다 |
| 오래 누르지 않음 | 게이지가 줄지 않는다 |
| 피버 중 업그레이드 구매 | 다음 공격부터 새 파워 × 배율로 계산한다 |
| 백그라운드·Editor 일시정지 | 게임 시간이 흐르지 않아 남은 시간도 줄지 않는다. 돌아오면 이어서 줄어든다 |
| 씬 다시 열기, 로그아웃 뒤 다른 계정 로그인 | `FeverManager`는 GameScene의 `---Manager---`에 있어 씬과 함께 사라진다. 다시 들어오면 클릭 수 0, 충전 중이다 |
| 로그인 없이 GameScene에서 바로 Play | 다른 Manager처럼 LoginScene으로 넘어간다. `FeverManager`는 이메일을 쓰지 않는다 |
| `FeverTable` 값이 잘못됨 (≤ 0 또는 연결 안 됨) | `FeverManager`가 시작할 때 예외 하나로 모두 알린다 |
| `DamageMultiplier`가 0 초과 1 미만 | 막지 않고 그대로 쓴다 |
| `FeverManager`가 씬에 없음 | `Capybara.Hit`은 배율 1로 보고 게이지를 채우지 않는다 (가정: 다른 Manager가 없을 때처럼 게임이 멈추지 않게 함) |

## 8. 코드 구조 (A안: 엔티티형 + static 퍼센트 계산)

[PRD](prd.md)의 ADR-001에서 정했다.

| 자리 | 클래스 | 하는 일 |
| --- | --- | --- |
| `InGame/Fever/4.Domain` | `Fever : IReadOnlyFever` | `ClickCount`, `RemainingTime`(`private set`)을 들고 `bool AddClick()`, `bool Tick(float deltaTime)`으로 바꾼다. 돌려주는 값은 "상태가 바뀌었는가"다. `IsActive`, `DamageMultiplier`, `GaugeRatio`, `GaugePercent`를 내어 준다 |
| | `Fever.ToPercent(int value, int max)`, `Fever.ToPercent(float value, float max)` | static. `value × 100 / max`를 정수로 버리고 0~100으로 자른다. int 쪽은 정수 나눗셈으로 계산한다 |
| | `IReadOnlyFever` | 화면과 `Capybara`가 읽는 약속 |
| | `FeverRule` (readonly struct) | `ClicksToFever`, `Duration`, `DamageMultiplier`. static `Validate(...)`가 오류 목록을 돌려주고, 생성자는 오류가 있으면 `ArgumentException`을 던진다 |
| | `FeverTableSO` | `[CreateAssetMenu]`. 세 값을 들고 읽기 프로퍼티만 내어 준다 |
| `InGame/Fever/3.Manager` | `FeverManager : SingletonBehaviour<FeverManager>` | `[DefaultExecutionOrder(-100)]`. `Awake`에서 표 검사 뒤 `new Fever(rule)`. `IReadOnlyFever Fever`, `event Action<IReadOnlyFever> OnFeverChanged`, `AddClick()`, `Update()`에서 `Tick(Time.deltaTime)` |
| `InGame/Capybara` | `Capybara.Hit` (고침) | 배율 읽기 → 곱한 `ClickInfo` → 골드 → 피드백 → 수동이면 `FeverManager.AddClick()`. `FeverManager`가 없으면 배율 1, 클릭 알리지 않음 |
| `UI/Fever` | `UI_FeverGauge` | `_fill`, `_percentText`, `_banner`, `_chargingSprite`, `_feverSprite`를 연결해 상태에 맞게 그린다 |
| 없음 | `2.UseCase`, `5.Repository` | Manager 하나만 쓰고 저장하지 않는다 |

- `Fever.Tick`은 `deltaTime ≤ 0`이거나 충전 중이면 아무것도 바꾸지 않고 `false`를 돌려준다.
- 구현할 때 `.claude/rules/ingame.md`의 공격 흐름과 스크립트 폴더 표에 피버를 더한다. `ClickInfo.Damage`가 `Hit` 전에는 곱하기 전 값, 피드백에서는 곱한 뒤 값이라는 점도 적는다.

## 9. EditMode 테스트 (`Assets/01_Script/Tests/Editor/Fever/`)

**`FeverTests`** (`new Fever(new FeverRule(30, 8f, 2))`로 만든다)
- 새로 만든 피버는 충전 중이고 클릭 수 0, 배율 1이다.
- 클릭을 29번 하면 아직 충전 중이고 클릭 수 29다.
- 클릭을 30번 하면 피버 중이 되고, 클릭 수 0, 남은 시간 8, 배율 2다.
- 충전 중 클릭은 `true`를, 피버 중 클릭은 `false`를 돌려주고 남은 시간과 클릭 수를 바꾸지 않는다.
- 피버 시작 뒤 7.99초를 `Tick`하면 아직 피버 중이고 `true`를 돌려준다.
- 피버 시작 뒤 8초를 `Tick`하면 충전 중이 되고 클릭 수 0, 배율 1이다.
- 피버 시작 뒤 한 번에 100초를 `Tick`하면 충전 중이 되고, 다음 클릭에서 클릭 수가 1이 된다 (넘친 시간을 넘기지 않음).
- 충전 중에 `Tick`하면 `false`를 돌려주고 클릭 수가 줄지 않는다.
- 피버 중에 `Tick(0)`이나 `Tick(-1)`을 하면 `false`를 돌려주고 남은 시간이 바뀌지 않는다.
- 클릭 15번 뒤 `GaugeRatio`는 0.5, `GaugePercent`는 50이다.
- 피버 시작 뒤 2초를 `Tick`하면 `GaugeRatio`는 0.75, `GaugePercent`는 75다.
- 배율이 0.5인 규칙으로 만든 피버는 피버 중 배율 0.5다.

**`ToPercent`** (`FeverTests` 안)
- `ToPercent(29, 30)`은 96, `ToPercent(30, 30)`은 100, `ToPercent(0, 30)`은 0이다.
- `ToPercent(3, 10)`은 30이다 (정수 나눗셈이라 29가 되지 않음).
- `ToPercent(6f, 8f)`는 75, `ToPercent(0f, 8f)`는 0이다.
- 범위를 넘는 값은 0~100으로 자른다 (`ToPercent(-1f, 8f)`는 0, `ToPercent(9f, 8f)`는 100).

**`FeverRuleTests`**
- 30, 8, 2로 만든 규칙은 세 값을 그대로 돌려준다.
- `Validate(30, 8f, 2)`는 빈 목록이다.
- `Validate(0, 0f, 0)`은 세 항목을 모두 알린다.
- 0 이하인 값이 있으면 생성자가 `ArgumentException`을 던진다.
- `Validate(30, 8f, 0.5)`는 빈 목록이다 (1 미만 배율 허용).

## 10. 범위 밖

[PRD](prd.md) 4절과 같다.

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

# 룰렛 구조 결정 기록 (ADR)

[spec.md](spec.md)의 기획을 어떤 코드 구조로 만들지 정한 기록이다. 스펙은 고치지 않았다.

- 기준 규칙: `.claude/rules/outgame.md` (5계층: Presentation → UseCase → Manager → Domain, Repository → Domain)
- 참고 구조: 출석([attendance/prd.md](../attendance/prd.md)의 ADR-001~006), 피버([fever/spec.md](../fever/spec.md) 8절)
- 각 결정은 Context(상황) / Decision(무엇을, 왜) / Alternatives(고르지 않은 안) / Trade-off(장점·단점)로 적는다.
- "(인터뷰)"는 이 ADR을 쓰며 개발자에게 물어 정한 것이다. 나머지는 기존 패턴을 따라 정했다.

## 한눈에 보기

| 계층 | 위치 | 클래스 |
| --- | --- | --- |
| Presentation | `Assets/01_Script/UI/Roulette/` | `UI_RoulettePopup`, `UI_RouletteWheel`, `UI_RouletteButton` |
| UseCase | `OutGame/Roulette/2.UseCase/` | `SpinRouletteUseCase` |
| Manager | `OutGame/Roulette/3.Manager/` | `RouletteManager : SingletonBehaviour<RouletteManager>` |
| Domain | `OutGame/Roulette/4.Domain/` | `Roulette`, `IReadOnlyRoulette`, `LastSpinDate`, `RouletteSlotSpec`, `RouletteTable`, `RouletteTableSO`, `RouletteSpinResult`, `IRouletteRepository` |
| Repository | `OutGame/Roulette/5.Repository/` | `PlayerPrefsRouletteRepository` |
| 기획 값 | `Assets/07_Data/` | `RouletteTable.asset` |

```
[SpinButton] → UI_RoulettePopup → SpinRouletteUseCase.Execute()
                                     ├─ RouletteManager.TrySpin(out result)
                                     │     ├─ RouletteTable.PickSlot(roll)      ← 난수는 Manager가 만들어 넣음
                                     │     ├─ Roulette.TrySpin(today)           ← 쓴 횟수 +1, 날짜 갱신
                                     │     ├─ 저장: 날짜 → 쓴 횟수
                                     │     ├─ OnRouletteChanged(IReadOnlyRoulette)  → 남은 횟수·RedDot·버튼
                                     │     └─ OnSpun(RouletteSpinResult)            → 휠 회전 시작
                                     └─ CurrencyManager.Add(result.Reward)
```

---

## ADR-001. 룰렛을 출석과 같은 엔티티형 5계층으로 만든다

- **Context**
  - 룰렛은 "오늘 쓴 횟수"와 "마지막으로 돌린 날짜"라는 계정별로 오래 남는 상태가 있고, 돌릴 때마다 상태가 바뀐다.
  - 하루 기준(로컬 자정), 시계 되돌림, 깨진 데이터 처리, "기록 저장 → 재화 지급" 순서가 출석과 거의 같다.
  - 재화 지급은 `CurrencyManager`가 맡고, Manager끼리는 서로 부르지 않는다.
- **Decision**
  - 출석 ADR-001(A안, 엔티티형)과 **같은 모양**으로 만든다. Domain에 엔티티 `Roulette`를 두고, 바깥에는 `IReadOnlyRoulette`로 읽기만 내어 준다.
  - `RouletteManager`가 엔티티를 들고 상태를 바꾸는 유일한 입구가 된다. 바꾼 뒤 저장하고 이벤트를 낸다.
  - 룰렛과 재화를 엮는 일은 `SpinRouletteUseCase`가 맡는다 (`CanExecute`, `Execute`).
  - **왜**: 이미 검증된 출석 구조를 그대로 쓰면 리뷰어가 새로 배울 것이 없고, 날짜·저장·지급 순서에 대한 판단을 다시 하지 않아도 된다. 규칙이 Domain에만 있어 날짜와 난수를 넣는 EditMode 테스트로 검증할 수 있다.
- **Alternatives**
  - **피버처럼 Manager 하나만 둔다 (UseCase·Repository 없음)**: 룰렛은 저장이 필요하고 재화 Manager와 엮여야 해서 맞지 않는다.
  - **출석 엔티티를 일반화해 "하루 N회 기능" 공용 엔티티로 합친다**: 출석은 누적형(받은 총 일수)이고 룰렛은 하루 단위 횟수라 상태 모양이 다르다. 합치면 두 기능의 규칙이 서로 묶인다.
- **Trade-off**
  - (+) 출석·업그레이드와 구조가 같아 읽고 리뷰하기 쉽다.
  - (+) 규칙이 Domain에 모여 있어 Unity 없이 테스트할 수 있다.
  - (−) 날짜 비교, 깨진 날짜 처리, 로그인 확인 같은 코드가 출석과 비슷하게 한 벌 더 생긴다.
  - (−) 나중에 서버가 추첨까지 맡게 되면 엔티티 규칙이 서버 규칙과 겹쳐 Manager와 Repository를 다시 손봐야 한다.

## ADR-002. 상태를 "오늘 쓴 횟수 + 마지막으로 돌린 날짜"로 들고 저장한다 (인터뷰)

- **Context**
  - 스펙은 "저장된 남은 횟수"라고 적었다. 기획 값(하루 최대 횟수)이 줄면 "최대로 자른다"는 가정도 있다.
  - 남은 횟수는 오늘 날짜와 하루 최대 횟수에 따라 달라지는 값이다.
- **Decision**
  - `Roulette`은 두 값을 든다.
    - `UsedCount`(int, 0 이상): 마지막으로 돌린 날 쓴 횟수
    - `LastSpinDate`: 마지막으로 돌린 날짜. 값 객체로 "없음/정상/깨짐"을 구별한다 (출석 `LastClaimDate`와 같은 모양).
  - 남은 횟수는 저장하지 않고 계산한다: `today > LastSpinDate`이거나 없음이면 `DailyMax`, 아니면 `max(0, DailyMax − UsedCount)`.
  - 돌리면 날짜가 지났으면 `UsedCount`를 0으로 보고 1 늘린다. `LastSpinDate`는 `max(기존 날짜, today)`로 둔다. 시계를 되돌려 돌린 뒤 날짜가 앞으로 당겨져, 원래 날짜로 돌아왔을 때 횟수가 다시 채워지는 꼼수를 막기 위해서다.
  - 하루 최대 횟수는 엔티티를 만들 때 넣어 준다 (검사를 통과한 `RouletteTable`의 값).
  - **왜**: "날짜가 바뀌면 복원"이 별도 쓰기 없이 계산만으로 끝나고, 최대 횟수가 바뀌어도 자르기 규칙이 따로 필요 없다. 남은 횟수가 언제나 0~최대 사이에 있으므로 스펙의 "최대로 자른다"와 결과가 같다.
- **Alternatives**
  - **남은 횟수 + 날짜 저장 (스펙 문구 그대로)**: 날짜가 바뀌면 최대 횟수를 다시 써야 하고, 최대 횟수가 줄었을 때 자르는 규칙이 따로 필요하다.
  - **돌린 시각 목록 저장**: 하루 단위 횟수에는 과하다.
- **Trade-off**
  - (+) 복원·자르기가 계산식 하나로 끝나 규칙이 적고, 테스트할 경계가 줄어든다.
  - (+) 기획자가 최대 횟수를 늘리면 그날 바로 늘어난 횟수가 적용된다.
  - (−) 저장 값(쓴 횟수)과 스펙·화면의 말(남은 횟수)이 달라, 코드를 읽을 때 한 번 바꿔 생각해야 한다.
  - (−) 최대 횟수를 하루 중간에 줄이면 이미 그만큼 쓴 유저는 남은 횟수가 0으로 보인다 (스펙의 자르기와 같은 결과).

## ADR-003. 추첨은 Domain의 순수 함수로 두고, 난수는 Manager가 만들어 넣는다

- **Context**
  - 스펙의 확률은 `칸 가중치 / 가중치 합`이고, 가중치 0인 칸은 뽑히지 않는다.
  - 출석은 `DateTime.Now`를 Manager 한 곳에서만 읽고 Domain에는 인자로 넣는다 (출석 ADR-003). 난수도 같은 문제(테스트에서 결과를 고정할 수 없음)가 있다.
- **Decision**
  - `RouletteTable.PickSlot(int roll)`이 `0 ≤ roll < TotalWeight`인 정수를 받아 칸 번호를 돌려준다. 칸 0부터 가중치를 누적해 `roll`이 처음 들어가는 칸을 고른다. 범위를 벗어난 `roll`은 예외로 막는다.
  - 난수(`UnityEngine.Random.Range(0, TotalWeight)`)를 만드는 곳은 `RouletteManager` **한 곳뿐**이다.
  - 엔티티 `Roulette`은 추첨을 모른다. 횟수와 날짜만 다룬다. 추첨(표)과 횟수(엔티티)를 엮는 일은 `RouletteManager.TrySpin`이 한다.
  - **왜**: 날짜를 인자로 받는 출석과 같은 방식이라 새 패턴이 아니고, 테스트에서 `roll` 경계값(0, 34, 35, 99)을 넣어 칸별 구간과 가중치 0인 칸을 정확히 확인할 수 있다.
- **Alternatives**
  - **`IRandom` 약속을 만들어 주입**: 바꿔 끼우기는 쉽지만, 정수 하나를 넘기면 되는 일에 약속·구현·가짜 구현이 생긴다.
  - **Domain이 `System.Random`을 직접 씀**: 테스트에서 결과를 고정할 수 없다.
  - **엔티티 `TrySpin`이 추첨까지 함**: 엔티티가 보상 표를 들어야 해서 상태(횟수)와 기획 값(표)이 섞인다.
- **Trade-off**
  - (+) 추첨 규칙을 난수 없이 결정적으로 테스트할 수 있다.
  - (+) 나중에 서버 추첨으로 바꾸면 `roll`(또는 칸 번호)을 서버에서 받는 곳 한 곳만 고친다.
  - (−) 실제 분포(35%가 정말 35%인지)는 `Random.Range`를 믿는다. 분포 자체는 테스트하지 않는다.

## ADR-004. 결과는 상태 이벤트와 별도인 "돌림" 이벤트로 화면에 알린다 (인터뷰)

- **Context**
  - 휠은 뽑힌 칸을 목표로 돌아야 하므로 화면이 결과(칸 번호·보상)를 알아야 한다.
  - `outgame.md`는 "버튼은 `Execute`로 넘기기만 하고, 결과는 직접 그리지 않고 변경 이벤트로 받는다", "Manager는 바꾼 뒤 변경 이벤트를 한 번 낸다"고 정한다.
  - 뽑힌 칸은 저장할 상태가 아니라 한 번 일어난 사건이다.
- **Decision**
  - `RouletteManager`는 이벤트를 **두 개** 낸다.
    - `OnRouletteChanged(IReadOnlyRoulette)`: 상태(쓴 횟수·날짜)가 바뀔 때. 돌렸을 때, 앱 복귀 때 날짜가 바뀌어 남은 횟수가 달라졌을 때. `RemainingText`, `RedDot`, `SpinButton` 활성 여부를 다시 그린다.
    - `OnSpun(RouletteSpinResult)`: 돌렸을 때만. `RouletteSpinResult`는 칸 번호와 보상(`Currency`)을 담은 값 객체다. 팝업이 휠 회전을 시작하고, 멈춘 뒤 문구에 쓸 보상을 기억한다.
  - `TrySpin` 한 번에 저장을 마친 뒤 `OnRouletteChanged` → `OnSpun` 순서로 한 번씩 낸다.
  - `SpinRouletteUseCase.Execute()`는 `bool`만 돌려준다. 화면은 결과를 반환값으로 받지 않는다.
  - **왜**: "결과는 이벤트로 받는다"는 화면 규칙을 그대로 지키면서, 저장하지 않는 사건 값을 엔티티에 섞지 않는다. 상태 이벤트만 구독하는 `UI_RouletteButton`은 돌림 이벤트를 몰라도 된다.
- **Alternatives**
  - **UseCase가 결과를 돌려줌 (`Execute(out RouletteSpinResult)`)**: 가장 단순하지만 화면 규칙의 예외가 된다.
  - **엔티티에 `LastResult`를 두고 이벤트 하나로 알림**: 이벤트는 하나지만, 날짜 복원으로 난 이벤트와 "방금 돌림"을 화면이 구별하기 어렵고, 저장하지 않는 값이 엔티티에 들어간다.
- **Trade-off**
  - (+) 화면 규칙과 엔티티의 "저장하는 상태만 든다"는 모양을 모두 지킨다.
  - (+) 이벤트마다 구독자가 분명하다 (버튼은 상태, 팝업은 상태 + 돌림).
  - (−) Manager 이벤트가 둘인 첫 사례라, "변경 이벤트를 한 번 낸다"는 규칙을 "상태 변경 이벤트는 한 번, 사건 이벤트는 따로"로 읽어야 한다. 구현할 때 `outgame.md`에 이 예외를 적는다.
  - (−) 두 이벤트의 순서에 화면이 기대게 된다 (상태 → 돌림).

## ADR-005. 기록을 먼저 저장하고 재화를 나중에 준다. 저장은 날짜 → 쓴 횟수 순서다

- **Context**
  - 스펙 4절: 누르는 순간 결과를 확정하고, 횟수를 먼저 저장한 뒤 젬을 준다. 중간에 앱이 꺼지면 보상을 잃을 수는 있어도 두 번 받으면 안 된다.
  - 저장 값이 둘(날짜, 쓴 횟수)이라 그 사이에 앱이 꺼질 수 있다.
- **Decision**
  - `SpinRouletteUseCase.Execute()`
    1. `CanExecute()`: 누른 순간의 오늘 날짜로 `RouletteManager.CanSpin()`을 다시 확인한다.
    2. `RouletteManager.TrySpin(out RouletteSpinResult result)`: 추첨 → 엔티티 갱신 → **날짜 저장 → 쓴 횟수 저장** → 이벤트 두 개.
    3. `CurrencyManager.Instance.Add(result.Reward)`.
  - **왜 날짜가 먼저인가**: 새 날 첫 회전에서
    - 날짜만 저장되고 꺼지면 → (오늘, 어제의 쓴 횟수)가 남아 그날 횟수를 잃는다. 두 번 받지는 않는다.
    - 쓴 횟수만 저장되고 꺼지면 → (어제, 1)이 남아 다시 켰을 때 "날짜 지남 → 최대 복원"이 되어 한 번 더 돌릴 수 있다. 이것을 막는다.
  - 출석 ADR과 같이 저장한 뒤 바로 `PlayerPrefs.Save()`를 부른다.
- **Alternatives**
  - **휠이 멈춘 뒤 지급**: 인터뷰(스펙 Q5)에서 고르지 않았다. 회전 중 종료로 보상을 잃는다.
  - **쓴 횟수 → 날짜 순서**: 위와 같이 하루 한 번 더 돌리는 구멍이 생긴다.
  - **두 값을 한 키에 묶어 저장 (`"2026-12-09|2"`)**: 원자적이지만 출석·재화의 "항목별 키" 모양과 달라지고 파싱 규칙이 생긴다.
- **Trade-off**
  - (+) 어떤 순간에 꺼져도 중복 회전·중복 지급이 없다.
  - (+) 출석과 같은 순서 원칙이라 리뷰할 때 같은 기준으로 본다.
  - (−) 드문 경우(저장 사이 종료) 유저가 횟수나 보상 한 번을 잃는다.
  - (−) HUD 젬 숫자가 휠이 멈추기 전에 오른다 (스펙에서 받아들임).

## ADR-006. 하루 기준·시계 되돌림·깨진 데이터는 출석 규칙을 그대로 따른다

- **Context**
  - 스펙 3절과 8절이 출석과 같은 기준(로컬 자정, 시계 되돌림 차단, 깨짐은 "오늘 다 씀")을 정한다.
- **Decision**
  - `DateTime.Now.Date`를 읽는 곳은 `RouletteManager.Today` 한 곳뿐이고, 엔티티의 판정 메서드는 모두 `DateTime today`를 받는다.
  - `today < LastSpinDate`이면 복원하지 않는다 (저장된 쓴 횟수 그대로).
  - 저장소는 날짜 키가 없으면 "없음", 읽히지 않으면 "깨짐"을 돌려주고, 쓴 횟수가 읽히지 않거나 음수이면 "깨짐" 표시와 함께 돌려준다. 예외는 던지지 않는다.
  - `Roulette.Restore(usedCount, usedCountBroken, lastSpinDate, today, dailyMax, out bool repaired)`가 깨짐을 "오늘 날짜, 쓴 횟수 = 최대"로 고친다. `RouletteManager`는 `repaired`이면 **바로 저장한다** (날짜 → 쓴 횟수). 저장하지 않으면 매일 "깨짐 → 오늘 다 씀"이 반복되기 때문이다.
  - 로그인 이메일이 없으면 출석과 같이 경고를 남기고 `LoginScene`을 연다. 씬이 바뀌기 전 한 프레임 동안 화면이 읽을 수 있게 저장소 없는 새 엔티티를 만든다.
  - 앱 복귀(`OnApplicationPause(false)`) 때 남은 횟수를 다시 계산해 달라졌을 때만 `OnRouletteChanged`를 낸다.
  - **왜**: 기획이 출석과 같은 기준을 요구하고, 이미 테스트된 판단(깨짐 처리, 복귀 갱신)을 같은 모양으로 다시 쓰면 실수가 적다.
- **Alternatives**
  - **출석의 `LastClaimDate`를 그대로 가져다 씀**: Domain끼리 값 객체를 쓰는 것은 규칙상 허용되지만, 이름이 "수령 날짜"라 룰렛에서 뜻이 어긋나고 출석 쪽을 고치면 룰렛이 함께 흔들린다.
  - **깨짐을 "한 번도 안 돌림"으로 봄**: 저장 값을 망가뜨려 하루 횟수를 다시 채우는 꼼수가 생긴다.
- **Trade-off**
  - (+) 두 기능의 날짜 동작이 똑같아 유저와 리뷰어 모두 예측하기 쉽다.
  - (+) 서버 시간으로 바꿀 때 `Today` 한 곳만 고친다.
  - (−) `LastSpinDate`가 `LastClaimDate`와 거의 같은 코드로 한 벌 더 생긴다.
  - (−) 데이터가 깨진 정상 유저는 최대 하루치 회전을 잃는다.

## ADR-007. 기획 값은 SO 하나에 모으고, Manager가 검사해 연출 값까지 내어 준다 (인터뷰)

- **Context**
  - 스펙 6절: 칸 6개(수량·가중치), 하루 최대 횟수, 회전 시간, 최소 바퀴 수를 모두 SO에 두고 시작할 때 한 번에 검사한다.
  - 회전 시간·최소 바퀴 수는 화면 연출에만 쓰인다.
  - 출석은 표 SO + 검사된 표(`AttendanceRewardSpec`, `AttendanceRewardTable`), 피버는 `FeverTableSO` 하나다.
- **Decision**
  - `RouletteTableSO`(`[CreateAssetMenu]`, 에셋 `Assets/07_Data/RouletteTable.asset`) 하나에 모든 값을 둔다.
    - 칸 목록: `RouletteSlotSpec`(젬 수량, 가중치) × 6
    - `DailyMaxCount`, `SpinDuration`, `MinTurns`
  - 칸 수 6은 Domain 상수 `RouletteTable.SlotCount`로 둔다. 프리팹의 `Amount0`~`Amount5`와 맞춘 값이다.
  - `RouletteManager.Awake`에서 표가 없으면 `InvalidOperationException`, 값이 잘못됐으면 `new RouletteTable(...)` 생성자가 잘못된 항목을 모두 모아 `ArgumentException` 하나를 던진다 (스펙 6절 목록).
  - 보상의 재화 종류는 표에 두지 않고 `CurrencyType.Gem`으로 고정한다. 스펙이 "모든 칸 젬"으로 정했기 때문이다. 칸 보상은 `Currency`로 바꿔 돌려준다.
  - 화면은 `RouletteManager`에서 `GetReward(slot)`, `SpinDuration`, `MinTurns`를 읽는다. SO를 직접 참조하지 않는다.
  - **왜**: 기획자가 에셋 하나만 보면 되고, 스펙의 "시작할 때 한 번에 검사"를 검사 지점 하나로 지킨다. "화면은 Manager로 값을 읽는다"는 규칙도 그대로다.
- **Alternatives**
  - **연출 값은 화면 스크립트의 `[SerializeField]`**: Manager는 연출을 몰라도 되지만 "모든 값은 SO"라는 스펙과 어긋나고 시작 검사에서 빠진다.
  - **SO 두 개 (규칙 표 / 연출 표)**: 책임은 깔끔히 나뉘지만 에셋과 검사 지점이 둘이 된다.
  - **칸마다 `CurrencyType`도 둠 (출석처럼)**: 골드 칸을 넣으면 아이콘도 바꿔야 하는데 프리팹에는 젬 아이콘뿐이라, 표에서 바꿀 수 있어도 화면이 따라가지 못한다.
- **Trade-off**
  - (+) 에셋 하나, 검사 한 곳. 잘못된 값은 시작할 때 바로 드러난다.
  - (+) 화면은 Manager만 알면 된다.
  - (−) Manager가 자기 규칙과 상관없는 연출 값(회전 시간, 바퀴 수)을 들고 있게 된다.
  - (−) 골드 칸이 필요해지면 표와 화면을 함께 고쳐야 한다.

## ADR-008. 휠 회전과 "회전 중" 잠금은 Presentation만 맡는다

- **Context**
  - 결과는 누르는 순간 확정되므로(ADR-005) 회전은 순수한 보여 주기다.
  - 회전 중에는 `SpinButton`·`CloseButton`을 막아야 하고, 멈춘 뒤에만 「젬 {n} 획득!」을 보인다.
  - 스펙 Edge Case: 백그라운드 동안 회전은 멈춰 있다가 이어진다 (게임 시간 기준).
- **Decision**
  - `UI_RouletteWheel`(`Wheel`에 붙임)이 회전을 맡는다.
    - `Spin(int slot, float duration, int minTurns, Action onFinished)`로 시작하고, 코루틴에서 `Time.deltaTime`으로 진행한다. 감속은 ease-out(예: `1 − (1 − t)³`)으로 한다.
    - 목표 각도는 static 함수 `CalculateTargetAngle(currentAngle, slot, slotCount, minTurns)`가 계산한다. 시계 방향으로 `minTurns`바퀴 + 현재 각도에서 목표 칸 가운데까지의 거리만큼 돈다. 지난번에 멈춘 각도에서 이어서 시작한다.
    - 칸 번호와 각도의 관계(칸 0의 위치, 칸 간격 60°)는 프리팹의 휠 그림을 보고 구현 이슈에서 정한다.
  - `UI_RoulettePopup`이 `_isSpinning`을 들고, `SpinButton` 활성 여부를 `SpinRouletteUseCase.CanExecute() && !_isSpinning`으로 정한다. `CloseButton`은 `!_isSpinning`이다.
  - `OnSpun`을 받으면 `_isSpinning = true`, 문구를 비우고 휠을 돌린다. 멈추면 `_isSpinning = false`, 「젬 {n} 획득!」을 보이고 버튼을 다시 맞춘다.
  - `UI_RouletteButton`은 HUD 버튼으로 팝업을 열고, `OnRouletteChanged`를 받아 `RedDot`을 켜고 끈다. 자동 열기는 없다.
  - Manager·Domain은 "회전 중"을 모른다.
  - **왜**: 회전 중 상태는 저장하지도, 다른 기능이 알 필요도 없는 화면 상태다. Manager에 두면 앱 종료·씬 전환 때 남는 상태가 생기고, 결과 확정 시점(누를 때)과 표시 시점(멈출 때)이 섞인다.
- **Alternatives**
  - **Manager가 `IsSpinning`을 들고 `CanSpin`에 포함**: 규칙 계층이 연출 시간을 알게 되고, 회전 중 앱이 꺼지면 상태가 어긋난다.
  - **Animator/애니메이션 클립으로 회전**: 목표 각도가 매번 달라 클립으로 만들기 어렵다.
  - **DOTween 같은 트윈 라이브러리**: 프로젝트에 없고, 코루틴 하나로 충분하다.
- **Trade-off**
  - (+) 규칙(횟수·추첨)과 연출이 완전히 나뉜다. 연출을 바꿔도 Domain 테스트가 흔들리지 않는다.
  - (+) `CalculateTargetAngle`은 static이라 EditMode 테스트로 목표 각도를 확인할 수 있다 (테스트 어셈블리가 `Assembly-CSharp`를 참조함).
  - (−) `SpinButton` 활성 조건이 UseCase와 화면 상태 두 곳에 걸친다.
  - (−) 회전 중 팝업 오브젝트가 꺼지면 코루틴이 멈춰 잠금이 풀리지 않을 수 있다. 회전 중에는 닫기를 막아 이 경우를 피하고, 팝업이 다시 켜질 때(`OnEnable`) 잠금을 푼다.

---

## EditMode 테스트 범위 (`Assets/01_Script/Tests/Editor/Roulette/`)

구현 이슈에서 자세히 정한다. 결정에 따라 아래를 확인할 수 있어야 한다.

- `Roulette`: 처음엔 남은 횟수가 최대, 돌리면 1 줄어듦, 0이면 돌릴 수 없음, 다음 날 최대로 복원, 쓰지 않은 횟수 이월 없음, 시계를 되돌리면 복원 안 됨, 되돌린 날 돌려도 `LastSpinDate`가 앞으로 당겨지지 않음, 깨짐이면 오늘 0회·내일 복원, 최대가 줄면 남은 횟수가 0 아래로 내려가지 않음
- `RouletteTable`: `PickSlot` 구간 경계(0, 34, 35, 59, 60 … 99), 가중치 0인 칸은 뽑히지 않음, 범위 밖 `roll`은 예외, 칸 수·수량·가중치·최대 횟수·회전 값 검사를 모두 모아 예외 하나
- `UI_RouletteWheel.CalculateTargetAngle`: 멈춘 각도가 목표 칸 가운데, 언제나 최소 바퀴 수 이상 회전, 한 방향으로만 증가

## 구현할 때 함께 고칠 것

- CLAUDE.md 「만들지 않는 것」에서 룰렛을 빼고, 용어 표에 `룰렛 | RouletteManager`를 더한다.
- `.claude/rules/outgame.md`에 ADR-004의 "사건 이벤트는 상태 이벤트와 따로 낼 수 있다"를 적는다.

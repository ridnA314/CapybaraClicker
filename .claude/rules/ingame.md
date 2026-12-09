---
paths:
  - "Assets/01_Script/InGame/**"
---

# 인게임 구조

## 공격 흐름

```
Clicker (---Click---/Clicker)        누름을 뗀 자리에서 Physics2D.OverlapPoint로 Capybara를 찾는다
AutoClicker (---Game---/Duck)        _interval초마다 카피바라 위치로 공격한다
        │ ClickInfo(Damage, HitPosition, ClickType)
        ▼
Capybara.Hit(clickInfo)
        ├─ 1. FeverManager.Fever.DamageMultiplier를 읽어 새 ClickInfo(Damage × 배율)를 만든다 (FeverManager가 없으면 배율 1, AddClick 생략)
        ├─ 2. CurrencyManager.Add(new Currency(Gold, 새 Damage)) ──▶ OnCurrencyChanged ──▶ UI_Currency.Refresh
        ├─ 3. FeedbackContainer.PlayAll(새 ClickInfo) ──▶ 각 IFeedback.Play(새 ClickInfo)
        └─ 4. 수동(ClickType.Manul)이면 FeverManager.AddClick() ──▶ OnFeverChanged ──▶ UI_FeverGauge.Refresh (맨 마지막)
```

- `ClickInfo`는 한 번의 공격 정보를 담는 읽기 전용 구조체다. `Damage`는 수동 공격이면 `UpgradeManager.ClickPower`, 자동 공격이면 `UpgradeManager.AutoPower`다. `HitPosition`은 수동이면 누른 월드 좌표, 자동이면 카피바라 위치다.
- `ClickInfo.Damage`는 `Hit`에 들어오기 전에는 피버 배율을 곱하기 전 값이다. `Hit` 안에서 배율을 곱한 새 `ClickInfo`를 만들고, 골드와 피드백에는 그 배율이 곱해진 값이 쓰인다. `AddClick`은 맨 마지막에 불러 30번째 클릭이 1배로 처리되게 한다.
- 피버 시간은 `FeverManager.Update`에서 줄고, `[DefaultExecutionOrder(-100)]`으로 공격(`Clicker`·`AutoClicker`)보다 먼저 돈다.
- `ClickType`은 `Manul`(수동)과 `Auto`(자동) 두 가지다. 코드의 철자가 `Manul`이므로 그대로 쓴다.
- 골드를 바꾸는 곳은 `Capybara.Hit` 하나다. 피드백과 이펙트는 게임 데이터를 바꾸지 않는다.

## 피드백

- 카피바라가 맞을 때 재생하는 연출은 모두 `IFeedback`(`Play(ClickInfo)`)을 구현한 컴포넌트다.
- `FeedbackContainer`는 `Awake`에서 자신과 자식의 `IFeedback`을 `GetComponentsInChildren`으로 모아 둔다. 새 피드백은 Capybara 루트나 그 자식에 붙이기만 하면 재생된다. Play 중에 붙인 피드백은 모이지 않는다.
- GameScene에서 피드백이 붙어 있는 자리:

| 오브젝트 | 피드백 | 연출 |
| --- | --- | --- |
| `Capybara` (루트) | `CameraShakeFeedback` | 수동 공격일 때만 메인 카메라를 흔든다 |
| | `DamageFloaterFeedback` | 맞은 자리 근처의 랜덤한 위치에 대미지 숫자를 띄운다 |
| | `HitEffectFeedback` | 맞은 자리에 타격 이펙트(`HitVfx`)를 재생한다 |
| `Capybara/Visual` | `ScaleFeedback` | 크기를 펀치한다 |
| | `FlashFeedback` | Sprite 색을 잠깐 바꿨다가 되돌린다 |
| `Capybara/Sound` | `SoundFeedback` | 피치를 조금씩 바꿔 효과음을 낸다 |

- 새 피드백은 `.claude/skills/add-feedback` 스킬의 절차와 규칙을 따른다.

## 이펙트와 풀링

- 공격할 때마다 생기는 오브젝트(대미지 숫자 `DamageFloater`, 타격 이펙트 `HitVfx`)는 `EffectFactory`(`---Manager---/EffectFactory`)가 LeanPool 풀에서 꺼내고 반납한다.
- `EffectFactory`는 `Awake`에서 프리팹마다 자식 풀(`Pool_DamageFloater`, `Pool_HitVfx`)을 만들고 `_preloadCount`개를 미리 만들어 둔다.
- 피드백은 `EffectFactory.Instance.CreateDamageFloater(clickInfo)`, `CreateHitVfx(position, scale)`처럼 요청만 한다. 반환값이 없고, 연출 시간(`DamageFloater.Duration`, 파티클의 `duration + startLifetime`)이 지나면 Factory가 반납한다.
- 이펙트 쪽(`DamageFloater`, HitVfx 프리팹)은 Factory도 풀도 모른다. 재사용될 때를 위해 `DamageFloater.Show`가 위치·글자·색·크기를 매번 다시 설정한다.
- 새 이펙트를 추가할 때는 `EffectFactory`에 프리팹 칸과 `Create<이름>` 메서드를 추가한다.

## 아웃게임과 닿는 곳

- `ClickInfo`의 대미지는 `UpgradeManager`의 `ClickPower`와 `AutoPower`로 정한다. 인게임에서 파워를 따로 계산하지 않는다.
- 골드는 `Capybara.Hit` 안에서 `CurrencyManager.Add`로만 올린다. 아웃게임을 쓰는 방법은 `.claude/rules/outgame.md`를 따른다.
- 화면에 보이는 큰 숫자는 `ToFormattedString()`으로 적는다.

## 스크립트 폴더

| 폴더 | 내용 |
| --- | --- |
| `01_Script/Core` | `SingletonBehaviour<T>`, `Number/NumberExtension` |
| `01_Script/InGame/Click` | `ClickInfo`·`ClickType`, `Clicker`, `AutoClicker` |
| `01_Script/InGame/Capybara` | `Capybara` |
| `01_Script/InGame/Fever` | `4.Domain`(`Fever`, `FeverRule`, `IReadOnlyFever`, `FeverTableSO`), `3.Manager`(`FeverManager`) |
| `01_Script/InGame/Feedback` | `IFeedback`, `FeedbackContainer`, 각 `<이름>Feedback` |
| `01_Script/InGame/DamageFloater` | `DamageFloater` |
| `01_Script/InGame/Factory` | `EffectFactory` |

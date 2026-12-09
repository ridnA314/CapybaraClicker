# 이슈 3. 피버 중 대미지 2배

- 기준: [issues.md](issues.md) 이슈 3, [prd.md](prd.md), [spec.md](spec.md)

## 1. 시그니처 (승인됨)

### 파일 자리

| 타입 | 종류 | 파일 |
| --- | --- | --- |
| `Fever` (고침) | class (엔티티). `DamageMultiplier`를 더한다 | `Assets/01_Script/InGame/Fever/4.Domain/Fever.cs` |
| `IReadOnlyFever` (고침) | interface. `DamageMultiplier`를 더한다 | `Assets/01_Script/InGame/Fever/4.Domain/IReadOnlyFever.cs` |
| `Capybara` (고침) | MonoBehaviour. `Hit`의 순서를 바꾼다 (EditMode 대상 아님, 시그니처 변화 없음) | `Assets/01_Script/InGame/Capybara/Capybara.cs` |

### 선언

```csharp
// 피버 상태를 읽기만 하는 약속. 이슈 1, 2의 멤버에 아래를 더한다.
public interface IReadOnlyFever
{
    // 지금 대미지 배율. 충전 중 1, 피버 중 규칙의 DamageMultiplier.
    double DamageMultiplier { get; }
}

public class Fever : IReadOnlyFever
{
    // 지금 대미지 배율. 충전 중 1, 피버 중 규칙의 DamageMultiplier.
    public double DamageMultiplier { get; }
}
```

### 실패하는 경우

| 대상 | 조건 | 결과 |
| --- | --- | --- |
| `Fever.DamageMultiplier` | 충전 중 | 규칙 값과 관계없이 1 |
| `Fever.DamageMultiplier` | 피버 중, 규칙 배율이 1 미만(0.5) | 막지 않고 0.5 그대로 |

가정: 이슈 1, 2의 승인된 시그니처는 바꾸지 않는다. 읽기 전용 계산 프로퍼티이므로 예외를 던지지 않는다. 배율 형식은 `FeverRule.DamageMultiplier`와 같은 `double`이다.

## 2. 테스트 시나리오 (승인됨)

테스트 파일: `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs`. 기본 피버는 `new Fever(new FeverRule(30, 8f, 2))`다.

### 정상
- [x] [정상] `Fever.DamageMultiplier` — 새로 만든 피버면 1이다
- [x] [정상] `Fever.DamageMultiplier` — `AddClick()`을 30번 하면 2다
- [x] [정상] `Fever.DamageMultiplier` — 규칙 (30, 8, 0.5)로 `AddClick()`을 30번 해 피버를 시작하면 0.5다

### 경계
- [x] [경계] `Fever.DamageMultiplier` — `AddClick()`을 29번 하면 아직 1이다
- [x] [경계] `Fever.DamageMultiplier` — 규칙 (1, 8, 2)로 첫 `AddClick()`을 하면 2다

### 예외
- [x] [예외] `Fever.DamageMultiplier` — 피버 중에 `AddClick()`을 해도 2 그대로다

### 완료 조건 대조

| EditMode 완료 조건 | 시나리오 |
| --- | --- |
| 새로 만든 피버: `DamageMultiplier` 1 | [정상] `Fever.DamageMultiplier` (생성 직후) |
| 30번 `AddClick()`한 피버: `DamageMultiplier` 2 | [정상] `Fever.DamageMultiplier` (30번) |
| 규칙 (30, 8, 0.5) 피버 시작: `DamageMultiplier` 0.5 | [정상] `Fever.DamageMultiplier` (0.5 규칙) |

더한 시나리오: 29번에서는 1배, 규칙 (1, 8, 2)로 30이 박히지 않았는지, 피버 중 `AddClick()` 뒤에도 배율 유지. 완료 조건에 더하자고 제안하는 것: 없음. `Capybara.Hit`의 순서는 EditMode로 확인할 수 없어 Play로 확인한다.

## 3. Play로 확인

테스트 시나리오가 아니다. 구현이 끝난 뒤 Unity Editor의 Play나 기기 빌드로 확인한다.

- [ ] Given 29번 누른 GameScene, When 30번째로 누르면, Then 그 클릭의 대미지 숫자와 오른 골드는 클릭 파워의 1배다.
- [ ] Given 피버가 시작된 상태, When 카피바라를 누르면, Then 대미지 숫자가 클릭 파워의 2배로 뜨고 골드도 그만큼 오른다.
- [x] Given 피버가 시작된 상태, When 오리가 공격하면, Then 대미지 숫자가 자동 파워의 2배로 뜨고 골드도 그만큼 오른다.
- [ ] Given 피버가 시작된 상태, When 업그레이드를 하나 사고 카피바라를 누르면, Then 대미지 숫자가 새 클릭 파워의 2배다.
- [x] Given 피버 전 충전 중, When 카피바라를 누르면, Then 대미지 숫자가 클릭 파워 그대로다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 시나리오 | OK | 정상 3 / 경계 2 / 예외 1, 이미 동작 0 |
| Red | OK | 새 테스트 6: 구현 없음 6 |
| Green | OK | 1번째 시도, 171/171 통과 |
| 화면 연결 | OK | 1바퀴, 스크립트 1 + 문서 1 / 에셋 0 (`Capybara.Hit`만 고침) |
| Play 확인 | 건너뜀 | 사용자 지시 |
| 검증 | OK | EditMode 3/3 충족, Play 6개는 코드·호출 경로만 확인(눌러 보지 않음) |
| Refactor | OK | 2개 중 2개, 건너뜀 0 |

### 사람이 Play로 볼 것

에이전트가 Play에서 눌러 보지 못했다. `Capybara.Hit`의 순서(배율 읽기 → 곱한 `ClickInfo` → 골드 → 피드백 → 수동이면 `AddClick`)와 수동·자동의 호출 경로는 검증이 코드로 확인했다.

- [ ] Given 29번 누른 GameScene, When 30번째로 누르면, Then 그 클릭의 대미지 숫자와 오른 골드는 클릭 파워의 1배다.
- [ ] Given 피버가 시작된 상태, When 카피바라를 누르면, Then 대미지 숫자가 클릭 파워의 2배로 뜨고 골드도 그만큼 오른다.
- [x] Given 피버가 시작된 상태, When 오리가 공격하면, Then 대미지 숫자가 자동 파워의 2배로 뜨고 골드도 그만큼 오른다.
- [ ] Given 피버가 시작된 상태, When 업그레이드를 하나 사고 카피바라를 누르면, Then 대미지 숫자가 새 클릭 파워의 2배다.
- [x] Given 피버 전 충전 중, When 카피바라를 누르면, Then 대미지 숫자가 클릭 파워 그대로다.
- [x] Given 코드를 고친 뒤, When Console을 보면, Then 컴파일 오류가 없다.

### 더 생각해 볼 시나리오 (검증 제안)

- [ ] [경계] `Fever.DamageMultiplier` — 30번 `AddClick()` 뒤에도 `ClickCount`는 0이고 `DamageMultiplier`는 2다
- [ ] [경계] `Fever.DamageMultiplier` — 피버 중 `AddClick()`이 `false`를 돌려줘도 `DamageMultiplier`는 2 그대로다

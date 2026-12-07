---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트를 추가할 때 쓴다. 예 - "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기"처럼 카피바라가 맞을 때 재생할 연출을 새로 만드는 요청.
---

# add-feedback

카피바라가 맞을 때 `FeedbackContainer`가 재생하는 새 피드백(`IFeedback` 구현체)을 하나 추가한다.

## 먼저 읽을 것

- `CLAUDE.md`
- `Assets/01_Script/InGame/Feedback/IFeedback.cs`
- `Assets/01_Script/InGame/Feedback/FeedbackContainer.cs`
- 같은 폴더의 기존 피드백 (`ScaleFeedback.cs`, `FlashFeedback.cs`, `SoundFeedback.cs` 등)
- `Assets/01_Script/InGame/Click/ClickInfo.cs` (피드백이 받는 클릭 정보)
- 프리팹을 띄우는 연출이면 `Assets/01_Script/InGame/Factory/EffectFactory.cs`와 이를 쓰는 `DamageFloaterFeedback.cs`, `HitEffectFeedback.cs`

## 작업 순서

1. `IFeedback.Play(ClickInfo clickInfo)`의 매개변수를 확인하고, 새 연출에 필요한 참조(SpriteRenderer, Camera, AudioSource 등)와 조절값(세기, 시간, 색 등)을 정한다.
2. 새 연출을 만들려면 `Capybara`, `FeedbackContainer`, `IFeedback`, `UpgradeManager`, `EffectFactory`나 기존 피드백을 바꿔야 한다면, **파일을 만들기 전에 멈추고** 무엇을 왜 바꿔야 하는지 사용자에게 알린다. 새 이펙트 프리팹을 띄우는 연출은 `EffectFactory`에 프리팹 칸과 `Create<이름>` 메서드를 추가해야 하므로 여기에 해당한다.
3. `Assets/01_Script/InGame/Feedback/`에 `<이름>Feedback.cs` 하나만 만든다.
4. 검사한다.
   - 서식: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`
   - 컴파일: Unity 에디터(Unity CLI/MCP)가 연결돼 있으면 다시 컴파일하고 Console에 오류가 없는지 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.

## 구현 규칙

- `Play`는 연출만 한다. 골드나 게임 데이터를 바꾸지 않는다.
- 다른 피드백, `Capybara`, `UpgradeManager`를 참조하지 않는다. 필요한 정보는 `ClickInfo`에서 얻는다.
- 이펙트 프리팹은 `Instantiate`/`Destroy`나 `LeanPool`로 직접 만들지 않고 `EffectFactory.Instance.Create<이름>(...)`으로 만든다. 꺼내기와 반납은 `EffectFactory`가 맡는다. `EffectFactory.Instance`가 없으면 `Debug.LogError`로 알리고 건너뛴다.
- 조절값은 기본값을 둔 `[SerializeField] private _camelCase` 필드로 둔다.
- 고정된 참조는 `Awake`에서 한 번 찾아 둔다. `Play`에서 매번 찾지 않는다.
- 같은 대상에 Tween을 다시 시작할 때는 이전 Tween을 끊고(`DOKill`) 기준값(원래 크기·색·위치)으로 되돌린 뒤 시작한다. 기준값은 `Awake`에서 저장해 둔다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 `Debug.LogError`로 어떤 오브젝트의 어떤 칸이 비었는지 알린다.
- 씬과 프리팹은 건드리지 않는다. 컴포넌트를 붙이는 일은 사용자에게 맡긴다.
- `CLAUDE.md`의 코드 규칙을 따른다: 클래스 위 한 줄 한국어 주석, 메서드 안 단계마다 한 줄 주석, Unity 메서드에 `private`, 중괄호는 새 줄, 공백 4칸, 줄 끝 공백 없음.

## 예시 골격

```csharp
using DG.Tweening;
using UnityEngine;

// 카피바라가 맞을 때 ...하는 피드백
public class ExampleFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private float _duration = 0.2f;

    private Transform _target;
    private Vector3 _originalScale;

    private void Awake()
    {
        // 연출할 대상과 기준값을 저장해 둔다
        _target = transform;
        _originalScale = _target.localScale;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 이전 연출을 끊고 기준값에서 다시 시작한다
        _target.DOKill();
        _target.localScale = _originalScale;

        // 새 연출을 재생한다
        _target.DOPunchScale(Vector3.one * 0.2f, _duration);
    }
}
```

## 보고할 것

- 새로 만든 파일, 기존 파일을 바꿨는지 여부 (바꾸지 않는 것이 기본)
- 서식 검사 결과, Console 확인 여부 (또는 "컴파일 미확인")
- 붙일 오브젝트: `FeedbackContainer`가 있는 Capybara 루트나 그 자식 중 어디에 붙이는지
- 연결할 Inspector 칸과 넣을 값
- Play 모드에서 카피바라를 눌렀을 때 보일 동작

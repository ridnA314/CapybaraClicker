using UnityEngine;

// 카피바라가 맞을 때 맞은 자리에 타격 이펙트를 재생하는 피드백
public class HitEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트 크기")]
    [SerializeField] private float _scale = 1f;

    public void Play(ClickInfo clickInfo)
    {
        // 이펙트를 만들 EffectFactory가 없으면 알리고 건너뛴다
        EffectFactory factory = EffectFactory.Instance;
        if (factory == null)
        {
            Debug.LogError($"{name}의 HitEffectFeedback: 씬에 EffectFactory가 없습니다.", this);
            return;
        }

        // 맞은 자리에 타격 이펙트를 재생한다
        factory.CreateHitVfx(clickInfo.HitPosition, _scale);
    }
}

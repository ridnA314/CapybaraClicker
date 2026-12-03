using UnityEngine;

// 카피바라가 맞을 때 맞은 자리 근처의 랜덤한 위치에 대미지 숫자를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("랜덤 오프셋 (맞은 자리 기준 ±값)")]
    [SerializeField] private Vector2 _randomOffset = new Vector2(0.4f, 0.2f);

    public void Play(ClickInfo clickInfo)
    {
        // 이펙트를 만들 EffectFactory가 없으면 알리고 건너뛴다
        EffectFactory factory = EffectFactory.Instance;
        if (factory == null)
        {
            Debug.LogError($"{name}의 DamageFloaterFeedback: 씬에 EffectFactory가 없습니다.", this);
            return;
        }

        // 맞은 자리에 랜덤한 오프셋을 더한다
        Vector2 offset = new Vector2(
            Random.Range(-_randomOffset.x, _randomOffset.x),
            Random.Range(-_randomOffset.y, _randomOffset.y));
        ClickInfo offsetClickInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 오프셋을 더한 자리에 대미지 숫자를 띄운다
        factory.CreateDamageFloater(offsetClickInfo);
    }
}

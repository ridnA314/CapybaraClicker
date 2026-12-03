using UnityEngine;

// 카피바라가 맞을 때 맞은 자리 근처의 랜덤한 위치에 대미지 숫자를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("띄울 대미지 숫자")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("랜덤 오프셋 (맞은 자리 기준 ±값)")]
    [SerializeField] private Vector2 _randomOffset = new Vector2(0.4f, 0.2f);

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 알린다
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError($"{name}의 DamageFloaterFeedback: Damage Floater Prefab 칸이 비어 있습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 띄울 수 없다
        if (_damageFloaterPrefab == null) return;

        // 맞은 자리에 랜덤한 오프셋을 더한다
        Vector2 offset = new Vector2(
            Random.Range(-_randomOffset.x, _randomOffset.x),
            Random.Range(-_randomOffset.y, _randomOffset.y));
        ClickInfo offsetClickInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 대미지 숫자를 만들어 오프셋을 더한 자리에 띄운다
        DamageFloater floater = Instantiate(_damageFloaterPrefab);
        floater.Show(offsetClickInfo);
    }
}

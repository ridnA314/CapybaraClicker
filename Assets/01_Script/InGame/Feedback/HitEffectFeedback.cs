using UnityEngine;

// 카피바라가 맞을 때 맞은 자리에 타격 이펙트를 재생하는 피드백
public class HitEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("재생할 타격 이펙트")]
    [SerializeField] private ParticleSystem _hitVfxPrefab;

    [Header("이펙트 크기")]
    [SerializeField] private float _scale = 1f;

    private float _lifetime;

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 알린다
        if (_hitVfxPrefab == null)
        {
            Debug.LogError($"{name}의 HitEffectFeedback: Hit Vfx Prefab 칸이 비어 있습니다.", this);
            return;
        }

        // 이펙트가 끝까지 재생되는 데 걸리는 시간을 저장해 둔다
        ParticleSystem.MainModule main = _hitVfxPrefab.main;
        _lifetime = main.duration + main.startLifetime.constantMax;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 재생할 수 없다
        if (_hitVfxPrefab == null) return;

        // 맞은 자리에 이펙트를 만들고 크기를 맞춘다
        ParticleSystem vfx = Instantiate(_hitVfxPrefab, clickInfo.HitPosition, Quaternion.identity);
        vfx.transform.localScale = Vector3.one * _scale;

        // 이펙트를 재생하고 다 끝나면 지운다
        vfx.Play();
        Destroy(vfx.gameObject, _lifetime);
    }
}

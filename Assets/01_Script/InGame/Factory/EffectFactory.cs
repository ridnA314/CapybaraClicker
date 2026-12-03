using Lean.Pool;
using UnityEngine;

// 이펙트 프리팹을 LeanPool 풀에서 꺼내 재생하고, 연출이 끝나면 풀로 반납하는 클래스
public class EffectFactory : SingletonBehaviour<EffectFactory>
{
    [Header("이펙트 프리팹")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;
    [SerializeField] private ParticleSystem _hitVfxPrefab;

    [Header("풀")]
    [SerializeField] private int _preloadCount = 10;

    private float _hitVfxLifetime;

    protected override void Awake()
    {
        base.Awake();

        // 중복으로 지워질 인스턴스면 풀을 만들지 않는다
        if (Instance != this) return;

        // 대미지 숫자 풀을 만든다
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError($"{name}의 EffectFactory: Damage Floater Prefab 칸이 비어 있습니다.", this);
        }
        else
        {
            CreatePool("Pool_DamageFloater", _damageFloaterPrefab.gameObject);
        }

        // 타격 이펙트 풀을 만들고 끝까지 재생되는 시간을 저장해 둔다
        if (_hitVfxPrefab == null)
        {
            Debug.LogError($"{name}의 EffectFactory: Hit Vfx Prefab 칸이 비어 있습니다.", this);
        }
        else
        {
            CreatePool("Pool_HitVfx", _hitVfxPrefab.gameObject);
            ParticleSystem.MainModule main = _hitVfxPrefab.main;
            _hitVfxLifetime = main.duration + main.startLifetime.constantMax;
        }
    }

    public void CreateDamageFloater(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 만들 수 없다
        if (_damageFloaterPrefab == null) return;

        // 풀에서 꺼내 대미지 숫자를 띄운다
        DamageFloater floater = LeanPool.Spawn(_damageFloaterPrefab);
        floater.Show(clickInfo);

        // 연출이 끝나면 풀로 반납한다
        LeanPool.Despawn(floater, floater.Duration);
    }

    public void CreateHitVfx(Vector2 position, float scale)
    {
        // 프리팹이 없으면 만들 수 없다
        if (_hitVfxPrefab == null) return;

        // 풀에서 꺼내 맞은 자리에 놓고 크기를 맞춘다
        ParticleSystem vfx = LeanPool.Spawn(_hitVfxPrefab, position, Quaternion.identity);
        vfx.transform.localScale = Vector3.one * scale;

        // 이펙트를 재생하고 다 끝나면 풀로 반납한다
        vfx.Play();
        LeanPool.Despawn(vfx, _hitVfxLifetime);
    }

    private void CreatePool(string poolName, GameObject prefab)
    {
        // 자식 오브젝트에 풀을 붙인다
        GameObject poolObject = new GameObject(poolName);
        poolObject.transform.SetParent(transform, false);
        LeanGameObjectPool pool = poolObject.AddComponent<LeanGameObjectPool>();

        // 프리팹을 지정하고 미리 만들어 둔다
        pool.Prefab = prefab;
        pool.Preload = _preloadCount;
        pool.PreloadAll();
    }
}

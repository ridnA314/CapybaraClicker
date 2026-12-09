using System;
using UnityEngine;

// Fever를 들고 상태를 바꾸는 유일한 입구. 바뀌면 이벤트로 알린다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverTableSO _table;

    private Fever _fever;

    // 바깥에는 읽기 전용으로만 내어 준다.
    public IReadOnlyFever Fever => _fever;

    // 상태가 바뀔 때마다 낸다.
    public event Action<IReadOnlyFever> OnFeverChanged;

    protected override void Awake()
    {
        base.Awake();

        // 표의 값으로 규칙을 만들고 피버를 만든다
        FeverRule rule = new FeverRule(_table.ClicksToFever, _table.Duration, _table.DamageMultiplier);
        _fever = new Fever(rule);
    }

    // 수동 클릭을 쌓고 바뀌면 알린다.
    public void AddClick()
    {
        // 클릭이 쌓였으면 이벤트를 낸다
        if (_fever.AddClick())
        {
            OnFeverChanged?.Invoke(_fever);
        }
    }
}

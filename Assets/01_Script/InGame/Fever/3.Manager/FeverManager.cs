using System;
using UnityEngine;

// Fever를 들고 상태를 바꾸는 유일한 입구. 바뀌면 이벤트로 알린다.
// Clicker·AutoClicker보다 먼저 Update를 돌려 피버가 끝나는 프레임의 공격이 1배가 되게 한다.
[DefaultExecutionOrder(-100)]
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

        // 표가 연결되지 않았으면 예외로 알린다
        if (_table == null)
        {
            throw new InvalidOperationException("FeverManager에 FeverTable이 연결되지 않았다.");
        }

        // 표의 값으로 규칙을 만들고 피버를 만든다 (잘못된 값이면 생성자 예외가 그대로 나간다)
        FeverRule rule = new FeverRule(_table.ClicksToFever, _table.Duration, _table.DamageMultiplier);
        _fever = new Fever(rule);
    }

    // 매 프레임 피버 시간을 줄이고 바뀌면 알린다.
    private void Update()
    {
        // 시간이 흘러 상태가 바뀌었으면 이벤트를 낸다
        if (_fever.Tick(Time.deltaTime))
        {
            OnFeverChanged?.Invoke(_fever);
        }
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

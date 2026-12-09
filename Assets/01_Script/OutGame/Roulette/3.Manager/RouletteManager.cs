using System;
using UnityEngine;

// 룰렛 기획 값 표와 룰렛 엔티티를 들고, 오늘 날짜로 추첨과 횟수 기록을 맡는 싱글톤 클래스.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private RouletteTableSO _table;

    // 기획 값으로 만든 룰렛 표.
    private RouletteTable _rouletteTable;

    // 지금 룰렛 상태. 상태를 바꾸는 곳은 이 Manager뿐이다.
    private Roulette _roulette;

    // 쓴 횟수나 날짜가 바뀔 때마다 바뀐 뒤의 룰렛을 담아 한 번 호출되는 상태 이벤트.
    public event Action<IReadOnlyRoulette> OnRouletteChanged;

    // 돌렸을 때만 뽑힌 칸과 보상을 담아 한 번 호출되는 사건 이벤트.
    public event Action<RouletteSpinResult> OnSpun;

    // 오늘 날짜. DateTime.Now.Date를 읽는 유일한 곳이다.
    public DateTime Today => DateTime.Now.Date;

    // 지금 룰렛 상태를 읽기 전용으로 내어 준다.
    public IReadOnlyRoulette Current => _roulette;

    // 하루에 돌릴 수 있는 최대 횟수.
    public int DailyMaxCount => _rouletteTable.DailyMaxCount;

    // 휠이 돌기 시작해서 멈출 때까지의 시간(초).
    public float SpinDuration => _rouletteTable.SpinDuration;

    // 목표 칸까지 가기 전에 도는 최소 바퀴 수.
    public int MinTurns => _rouletteTable.MinTurns;

    // 표로 룰렛 표와 한 번도 돌리지 않은 룰렛을 만든다.
    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        // 표가 연결되지 않았으면 시작할 수 없다.
        if (_table == null)
        {
            throw new InvalidOperationException("RouletteTableSO가 연결되지 않았습니다.");
        }

        // 기획 값으로 룰렛 표를 만든다.
        _rouletteTable = new RouletteTable(_table.Slots, _table.DailyMaxCount, _table.SpinDuration, _table.MinTurns);

        // 하루 최대 횟수로 룰렛을 만든다. (저장은 태스크 3에서 더한다)
        _roulette = new Roulette(_rouletteTable.DailyMaxCount);
    }

    // 오늘 날짜 기준 남은 횟수.
    public int GetRemaining()
    {
        // 오늘 날짜로 엔티티에 묻는다.
        return _roulette.GetRemaining(Today);
    }

    // 오늘 돌릴 수 있는지 본다.
    public bool CanSpin()
    {
        // 오늘 날짜로 엔티티에 묻는다.
        return _roulette.CanSpin(Today);
    }

    // 칸 번호(0부터)의 보상을 돌려준다.
    public Currency GetReward(int slot)
    {
        // 룰렛 표에서 그 칸의 보상을 읽는다.
        return _rouletteTable.GetReward(slot);
    }

    // 가중치로 칸을 뽑고 오늘 날짜로 한 번 돌린 것을 기록한다. 성공하면 OnRouletteChanged → OnSpun 순서로 한 번씩 낸다.
    public bool TrySpin(out RouletteSpinResult result)
    {
        // 오늘 돌릴 수 없으면 결과 없이 실패한다.
        if (!_roulette.CanSpin(Today))
        {
            result = default;
            return false;
        }

        // 난수를 만들어 가중치로 칸을 뽑는다. 난수를 만드는 곳은 여기뿐이다.
        int roll = UnityEngine.Random.Range(0, _rouletteTable.TotalWeight);
        int slot = _rouletteTable.PickSlot(roll);

        // 오늘 날짜로 돌린 것을 기록한다.
        _roulette.TrySpin(Today);

        // 뽑힌 칸과 보상으로 결과를 만든다.
        result = new RouletteSpinResult(slot, _rouletteTable.GetReward(slot));

        // 상태가 바뀐 것을 먼저 알리고, 돌린 사건을 알린다.
        OnRouletteChanged?.Invoke(_roulette);
        OnSpun?.Invoke(result);
        return true;
    }
}

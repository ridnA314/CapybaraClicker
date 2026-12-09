using System;
using System.Collections.Generic;

// 룰렛 기획 값을 들고 칸 보상과 가중치 추첨을 맡는 표. 값 검사는 태스크 3에서 더한다.
public sealed class RouletteTable
{
    // 룰렛 칸 수. 프리팹의 Amount0~Amount5와 맞춘 값이다.
    public const int SlotCount = 6;

    // 칸 번호 순서대로의 젬 수량.
    private readonly List<double> _amounts = new List<double>();

    // 칸 번호 순서대로의 가중치.
    private readonly List<int> _weights = new List<int>();

    // 칸 기획 값과 하루 최대 횟수, 회전 시간, 최소 바퀴 수로 표를 만든다.
    public RouletteTable(IReadOnlyList<RouletteSlotSpec> slots, int dailyMaxCount, float spinDuration, int minTurns)
    {
        // 칸 목록이 없으면 표를 만들 수 없다.
        if (slots == null)
        {
            throw new ArgumentNullException(nameof(slots), "룰렛 칸 목록이 비어 있습니다.");
        }

        // 칸마다 수량과 가중치를 순서대로 담고 가중치 합을 구한다.
        foreach (RouletteSlotSpec slot in slots)
        {
            _amounts.Add(slot.Amount);
            _weights.Add(slot.Weight);
            TotalWeight += slot.Weight;
        }

        // 나머지 기획 값을 담는다.
        DailyMaxCount = dailyMaxCount;
        SpinDuration = spinDuration;
        MinTurns = minTurns;
    }

    // 6칸 가중치 합.
    public int TotalWeight { get; }

    // 하루에 돌릴 수 있는 최대 횟수.
    public int DailyMaxCount { get; }

    // 휠이 돌기 시작해서 멈출 때까지의 시간(초).
    public float SpinDuration { get; }

    // 목표 칸까지 가기 전에 도는 최소 바퀴 수.
    public int MinTurns { get; }

    // 칸 번호(0부터)의 보상을 젬 Currency로 돌려준다.
    public Currency GetReward(int slot)
    {
        // 그 칸의 수량으로 젬 보상을 만든다.
        return new Currency(CurrencyType.Gem, _amounts[slot]);
    }

    // 0 이상 TotalWeight 미만의 roll이 들어가는 칸 번호를 돌려준다. 칸 0부터 가중치를 누적해 고른다.
    public int PickSlot(int roll)
    {
        // 범위를 벗어난 roll은 막는다.
        if (roll < 0 || roll >= TotalWeight)
        {
            throw new ArgumentOutOfRangeException(nameof(roll), roll, $"roll은 0 이상 {TotalWeight} 미만이어야 합니다.");
        }

        // 칸 0부터 가중치를 누적해 roll이 처음 들어가는 칸을 찾는다.
        int cumulative = 0;
        for (int i = 0; i < _weights.Count; i++)
        {
            cumulative += _weights[i];
            if (roll < cumulative)
            {
                return i;
            }
        }

        // 범위 검사를 통과했으면 여기 오지 않는다.
        throw new InvalidOperationException("가중치 누적이 TotalWeight와 맞지 않습니다.");
    }
}

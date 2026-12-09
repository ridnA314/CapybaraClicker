using System;
using System.Collections.Generic;

// 검사를 통과한 룰렛 기획 값을 들고 칸 보상과 가중치 추첨을 맡는 표. 잘못된 값으로는 만들어지지 않는다.
public sealed class RouletteTable
{
    // 룰렛 칸 수. 프리팹의 Amount0~Amount5와 맞춘 값이다.
    public const int SlotCount = 6;

    // 칸 번호 순서대로의 젬 수량.
    private readonly List<double> _amounts = new List<double>();

    // 칸 번호 순서대로의 가중치.
    private readonly List<int> _weights = new List<int>();

    // 칸 기획 값과 하루 최대 횟수, 회전 시간, 최소 바퀴 수로 표를 만든다. 잘못된 값이 있으면 모두 모아 ArgumentException 하나를 던진다.
    public RouletteTable(IReadOnlyList<RouletteSlotSpec> slots, int dailyMaxCount, float spinDuration, int minTurns)
    {
        // 칸 목록이 없으면 표를 만들 수 없다.
        if (slots == null)
        {
            throw new ArgumentNullException(nameof(slots), "룰렛 칸 목록이 비어 있습니다.");
        }

        // 잘못된 값을 모두 모아 하나라도 있으면 한 번에 알린다.
        List<string> errors = Validate(slots, dailyMaxCount, spinDuration, minTurns);
        if (errors.Count > 0)
        {
            throw new ArgumentException($"룰렛 기획 값이 잘못되었습니다.\n{string.Join("\n", errors)}", nameof(slots));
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

    // 칸 수, 칸마다 수량·가중치, 가중치 합, 하루 최대 횟수, 회전 시간, 최소 바퀴 수의 잘못된 곳을 모두 모아 돌려준다.
    private static List<string> Validate(IReadOnlyList<RouletteSlotSpec> slots, int dailyMaxCount, float spinDuration, int minTurns)
    {
        // 잘못된 곳을 모을 목록을 만든다.
        List<string> errors = new List<string>();

        // 칸 수가 프리팹의 칸 수와 다르면 적는다.
        if (slots.Count != SlotCount)
        {
            errors.Add($"칸 수가 {SlotCount}개가 아닙니다: {slots.Count}개");
        }

        // 칸마다 수량과 가중치를 보고 가중치 합을 구한다.
        long totalWeight = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            // 칸이 비어 있으면 나머지는 볼 수 없으니 다음 칸으로 넘어간다.
            RouletteSlotSpec slot = slots[i];
            if (slot == null)
            {
                errors.Add($"칸 {i}이 비어 있습니다.");
                continue;
            }

            // 수량이 0 이하이거나 NaN·무한대이면 적는다.
            if (double.IsNaN(slot.Amount) || double.IsInfinity(slot.Amount) || slot.Amount <= 0)
            {
                errors.Add($"칸 {i}의 수량은 0보다 큰 유한한 수여야 합니다: {slot.Amount}");
            }

            // 가중치가 음수이면 적는다.
            if (slot.Weight < 0)
            {
                errors.Add($"칸 {i}의 가중치는 0 이상이어야 합니다: {slot.Weight}");
            }

            // 가중치 합에 더한다.
            totalWeight += slot.Weight;
        }

        // 가중치 합이 0 이하이면 어떤 칸도 뽑을 수 없다.
        if (totalWeight <= 0)
        {
            errors.Add($"가중치 합은 0보다 커야 합니다: {totalWeight}");
        }

        // 가중치 합이 int 범위를 넘으면 TotalWeight가 넘쳐 추첨이 깨진다.
        if (totalWeight > int.MaxValue)
        {
            errors.Add($"가중치 합은 {int.MaxValue} 이하여야 합니다: {totalWeight}");
        }

        // 하루 최대 횟수가 0 이하이면 적는다.
        if (dailyMaxCount <= 0)
        {
            errors.Add($"하루 최대 횟수는 0보다 커야 합니다: {dailyMaxCount}");
        }

        // 회전 시간이 0 이하이거나 NaN·무한대이면 적는다.
        if (float.IsNaN(spinDuration) || float.IsInfinity(spinDuration) || spinDuration <= 0)
        {
            errors.Add($"회전 시간은 0보다 큰 유한한 수여야 합니다: {spinDuration}");
        }

        // 최소 바퀴 수가 0 이하이면 적는다.
        if (minTurns <= 0)
        {
            errors.Add($"최소 바퀴 수는 0보다 커야 합니다: {minTurns}");
        }

        // 모은 목록을 돌려준다.
        return errors;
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

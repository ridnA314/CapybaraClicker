using System;

// 마지막으로 돌린 날 쓴 횟수와 그 날짜를 들고 하루 횟수 규칙을 맡는 룰렛 엔티티.
public class Roulette : IReadOnlyRoulette
{
    // 하루 최대 횟수를 받아 한 번도 돌리지 않은 룰렛을 만든다.
    public Roulette(int dailyMax)
    {
        // 하루 최대 횟수를 둔다.
        DailyMax = dailyMax;

        // 쓴 횟수 0, 마지막 날짜 "없음"으로 둔다.
        UsedCount = 0;
        LastSpinDate = LastSpinDate.None;
    }

    // 하루에 돌릴 수 있는 최대 횟수.
    public int DailyMax { get; }

    // 마지막으로 돌린 날 쓴 횟수.
    public int UsedCount { get; private set; }

    // 마지막으로 돌린 날짜.
    public LastSpinDate LastSpinDate { get; private set; }

    // 오늘 날짜 기준 남은 횟수. 날짜가 지났으면 최대, 아니면 max(0, 최대 − 쓴 횟수)다.
    public int GetRemaining(DateTime today)
    {
        // 한 번도 안 돌렸거나 날짜가 지났으면 최대 횟수다.
        if (IsNewDay(today))
        {
            return DailyMax;
        }

        // 같은 날이면 최대에서 쓴 횟수를 빼고 0 아래로 내려가지 않게 한다.
        return Math.Max(0, DailyMax - UsedCount);
    }

    // 오늘 날짜로 돌릴 수 있는지 본다.
    public bool CanSpin(DateTime today)
    {
        // 남은 횟수가 1 이상이면 돌릴 수 있다.
        return GetRemaining(today) > 0;
    }

    // 오늘 날짜로 한 번 돌린 것을 기록한다. 돌릴 수 없으면 아무것도 바꾸지 않고 false를 돌려준다.
    public bool TrySpin(DateTime today)
    {
        // 남은 횟수가 없으면 실패한다.
        if (!CanSpin(today))
        {
            return false;
        }

        // 날짜가 지났으면 쓴 횟수를 0으로 보고 시작한다.
        if (IsNewDay(today))
        {
            UsedCount = 0;
        }

        // 쓴 횟수를 1 늘리고 마지막 날짜를 오늘로 둔다.
        UsedCount++;
        LastSpinDate = LastSpinDate.From(today);
        return true;
    }

    // 한 번도 안 돌렸거나 오늘이 마지막으로 돌린 날짜보다 뒤인지 본다.
    private bool IsNewDay(DateTime today)
    {
        // 날짜가 없으면 새 날로 본다.
        if (!LastSpinDate.HasValue)
        {
            return true;
        }

        // 시각 없이 날짜로만 비교한다.
        return today.Date > LastSpinDate.Date;
    }
}

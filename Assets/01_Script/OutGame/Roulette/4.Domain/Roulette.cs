using System;

// 마지막으로 돌린 날 쓴 횟수와 그 날짜를 들고 하루 횟수 규칙을 맡는 룰렛 엔티티.
public class Roulette : IReadOnlyRoulette
{
    // 하루 최대 횟수를 받아 한 번도 돌리지 않은 룰렛을 만든다.
    public Roulette(int dailyMax)
        : this(dailyMax, 0, LastSpinDate.None)
    {
    }

    // 저장된 쓴 횟수와 마지막 날짜로 룰렛을 만든다. 쓴 횟수가 음수이면 ArgumentOutOfRangeException을 던진다.
    private Roulette(int dailyMax, int usedCount, LastSpinDate lastSpinDate)
    {
        // 쓴 횟수가 음수이면 예외를 던진다.
        if (usedCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(usedCount), usedCount, "쓴 횟수는 0 이상이어야 한다.");
        }

        // 하루 최대 횟수, 쓴 횟수, 마지막 날짜를 둔다.
        DailyMax = dailyMax;
        UsedCount = usedCount;
        LastSpinDate = lastSpinDate;
    }

    // 저장 값으로 룰렛을 복원한다. 쓴 횟수나 날짜가 깨졌으면 "오늘, 쓴 횟수 = 최대"로 고치고 repaired를 true로 돌려준다.
    public static Roulette Restore(int usedCount, bool usedCountBroken, LastSpinDate lastSpinDate, DateTime today, int dailyMax, out bool repaired)
    {
        // 하나라도 깨졌으면 오늘 다 쓴 것으로 고친다.
        if (usedCountBroken || lastSpinDate.IsBroken)
        {
            repaired = true;
            return new Roulette(dailyMax, dailyMax, LastSpinDate.From(today));
        }

        // 정상이면 그대로 복원한다.
        repaired = false;
        return new Roulette(dailyMax, usedCount, lastSpinDate);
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

        // 같은 날이거나 시계가 되돌려졌으면 최대에서 쓴 횟수를 빼고 0 아래로 내려가지 않게 한다.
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

        // 쓴 횟수를 1 늘린다.
        UsedCount++;

        // 마지막 날짜는 기존 날짜와 오늘 중 늦은 날로 둔다. 되돌린 시계로 돌려도 날짜가 앞으로 당겨지지 않는다.
        if (!LastSpinDate.HasValue || today.Date > LastSpinDate.Date)
        {
            LastSpinDate = LastSpinDate.From(today);
        }

        return true;
    }

    // 한 번도 안 돌렸거나 오늘이 마지막으로 돌린 날짜보다 뒤인지 본다.
    private bool IsNewDay(DateTime today)
    {
        // 날짜가 깨졌으면 오늘 다 쓴 것으로 보아 새 날이 아니다.
        // Restore가 깨진 날짜를 언제나 고쳐 지금은 닿지 않지만, 깨짐을 "새 날"로 오해해 횟수가 다시 채워지는 일을 막으려고 남긴다.
        if (LastSpinDate.IsBroken)
        {
            return false;
        }

        // 날짜가 없으면 새 날로 본다.
        if (!LastSpinDate.HasValue)
        {
            return true;
        }

        // 시각 없이 날짜로만 비교한다. 같은 날이거나 앞이면(시계를 되돌림) 새 날이 아니다.
        return today.Date > LastSpinDate.Date;
    }
}

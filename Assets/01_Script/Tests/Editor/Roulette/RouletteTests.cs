using System;
using NUnit.Framework;

// 룰렛 엔티티가 하루 횟수 규칙대로 동작하는지 확인하는 테스트.
// "오늘"은 2026-12-09 00:00:00이고, 하루 최대 횟수는 3이다.
public class RouletteTests
{
    // 하루 최대 횟수.
    private const int DailyMax = 3;

    // 테스트에서 쓰는 오늘 날짜.
    private static readonly DateTime Today = new DateTime(2026, 12, 9);

    // 테스트에서 쓰는 어제 날짜.
    private static readonly DateTime Yesterday = new DateTime(2026, 12, 8);

    // 주어진 날짜에 count번 돌린 룰렛을 만든다.
    private static Roulette CreateSpun(DateTime date, int count)
    {
        // 새 룰렛을 만들고 그 날짜로 count번 돌린다.
        Roulette roulette = new Roulette(DailyMax);
        for (int i = 0; i < count; i++)
        {
            roulette.TrySpin(date);
        }

        // 돌린 룰렛을 돌려준다.
        return roulette;
    }

    [Test]
    public void 최대_3으로_새로_만든_룰렛은_오늘_남은_횟수가_3이고_돌릴_수_있다()
    {
        // 준비: 새 룰렛을 만든다.
        Roulette roulette = new Roulette(DailyMax);

        // 실행: 오늘 남은 횟수와 돌릴 수 있는지 읽는다.
        int remaining = roulette.GetRemaining(Today);
        bool canSpin = roulette.CanSpin(Today);

        // 확인: 3이고 돌릴 수 있다.
        Assert.That(remaining, Is.EqualTo(3));
        Assert.That(canSpin, Is.True);
    }

    [Test]
    public void 새_룰렛을_오늘_한_번_돌리면_true이고_남은_횟수_2_쓴_횟수_1_날짜는_오늘이다()
    {
        // 준비: 새 룰렛을 만든다.
        Roulette roulette = new Roulette(DailyMax);

        // 실행: 오늘 한 번 돌린다.
        bool spun = roulette.TrySpin(Today);

        // 확인: 성공하고 횟수와 날짜가 바뀐다.
        Assert.That(spun, Is.True);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(2));
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(LastSpinDate.From(Today)));
    }

    [Test]
    public void 오늘_세_번_돌린_룰렛을_오늘_또_돌리면_false이고_쓴_횟수는_3_그대로다()
    {
        // 준비: 오늘 세 번 돌린 룰렛을 만든다.
        Roulette roulette = CreateSpun(Today, 3);

        // 실행: 오늘 한 번 더 돌린다.
        bool spun = roulette.TrySpin(Today);

        // 확인: 실패하고 쓴 횟수는 그대로다.
        Assert.That(spun, Is.False);
        Assert.That(roulette.UsedCount, Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today), Is.False);
    }

    [Test]
    public void 어제_세_번_돌린_룰렛의_오늘_남은_횟수는_3이다()
    {
        // 준비: 어제 세 번 돌린 룰렛을 만든다.
        Roulette roulette = CreateSpun(Yesterday, 3);

        // 실행: 오늘 남은 횟수를 읽는다.
        int remaining = roulette.GetRemaining(Today);

        // 확인: 최대 횟수로 돌아온다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 어제_한_번만_돌린_룰렛의_오늘_남은_횟수는_3이다()
    {
        // 준비: 어제 한 번만 돌린 룰렛을 만든다.
        Roulette roulette = CreateSpun(Yesterday, 1);

        // 실행: 오늘 남은 횟수를 읽는다.
        int remaining = roulette.GetRemaining(Today);

        // 확인: 쓰지 않은 횟수가 넘어오지 않고 3이다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 어제_세_번_돌린_룰렛을_오늘_돌리면_쓴_횟수_1_날짜는_오늘이다()
    {
        // 준비: 어제 세 번 돌린 룰렛을 만든다.
        Roulette roulette = CreateSpun(Yesterday, 3);

        // 실행: 오늘 한 번 돌린다.
        bool spun = roulette.TrySpin(Today);

        // 확인: 쓴 횟수는 0부터 다시 세어 1이고 날짜는 오늘이다.
        Assert.That(spun, Is.True);
        Assert.That(roulette.UsedCount, Is.EqualTo(1));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(LastSpinDate.From(Today)));
    }

    [Test]
    public void 오늘_두_번_돌린_룰렛을_어제_날짜로_돌려도_LastSpinDate는_오늘_그대로다()
    {
        // 준비: 오늘 두 번 돌린 룰렛을 만든다.
        Roulette roulette = CreateSpun(Today, 2);

        // 실행: 시계를 되돌려 어제 날짜로 돌린다.
        roulette.TrySpin(Yesterday);

        // 확인: 마지막 날짜가 어제로 당겨지지 않는다.
        Assert.That(roulette.LastSpinDate, Is.EqualTo(LastSpinDate.From(Today)));
    }

    [Test]
    public void 마지막_날짜가_오늘이고_쓴_횟수_3이면_어제_날짜의_남은_횟수는_0이다()
    {
        // 준비: 오늘 세 번 돌린 룰렛을 만든다.
        Roulette roulette = CreateSpun(Today, 3);

        // 실행: 시계를 되돌려 어제 날짜로 남은 횟수를 읽는다.
        int remaining = roulette.GetRemaining(Yesterday);

        // 확인: 복원하지 않아 0이다.
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 시계를_되돌려_한_번_돌린_룰렛은_원래_날짜에_다시_3으로_채워지지_않는다()
    {
        // 준비: 오늘 두 번 돌린 뒤 시계를 되돌려 어제 날짜로 한 번 더 돌린다.
        Roulette roulette = CreateSpun(Today, 2);
        roulette.TrySpin(Yesterday);

        // 실행: 원래 날짜(오늘)로 남은 횟수를 읽는다.
        int remaining = roulette.GetRemaining(Today);

        // 확인: 다시 채워지지 않고 0이다.
        Assert.That(remaining, Is.EqualTo(0));
    }

    [Test]
    public void 날짜가_깨진_저장_값을_Restore하면_repaired이고_오늘_0_내일_3이다()
    {
        // 실행: 날짜가 깨진 저장 값으로 복원한다.
        Roulette roulette = Roulette.Restore(1, false, LastSpinDate.Broken, Today, DailyMax, out bool repaired);

        // 확인: 고쳤다고 알리고, 오늘은 다 쓴 것으로 보며 내일은 다시 채워진다.
        Assert.That(repaired, Is.True);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
        Assert.That(roulette.GetRemaining(Today.AddDays(1)), Is.EqualTo(3));
    }

    [Test]
    public void 쓴_횟수가_깨진_저장_값을_Restore하면_repaired이고_오늘_남은_횟수는_0이다()
    {
        // 실행: 쓴 횟수가 깨진 저장 값으로 복원한다.
        Roulette roulette = Roulette.Restore(0, true, LastSpinDate.From(Yesterday), Today, DailyMax, out bool repaired);

        // 확인: 고쳤다고 알리고 오늘은 다 쓴 것으로 본다.
        Assert.That(repaired, Is.True);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(LastSpinDate.From(Today)));
    }

    [Test]
    public void 정상_저장_값_오늘_1을_Restore하면_repaired가_아니고_남은_횟수는_2다()
    {
        // 실행: 정상 저장 값으로 복원한다.
        Roulette roulette = Roulette.Restore(1, false, LastSpinDate.From(Today), Today, DailyMax, out bool repaired);

        // 확인: 고치지 않았고 남은 횟수는 2다.
        Assert.That(repaired, Is.False);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(2));
    }

    [Test]
    public void 저장_값_오늘_3을_최대_2로_Restore하면_남은_횟수는_0이다()
    {
        // 실행: 최대가 줄어든 표로 복원한다.
        Roulette roulette = Roulette.Restore(3, false, LastSpinDate.From(Today), Today, 2, out bool _);

        // 확인: 0 아래로 내려가지 않는다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
    }

    [Test]
    public void 날짜와_쓴_횟수가_모두_깨진_저장_값을_Restore하면_repaired이고_오늘_0_내일_3이다()
    {
        // 실행: 두 값이 모두 깨진 저장 값으로 복원한다.
        Roulette roulette = Roulette.Restore(0, true, LastSpinDate.Broken, Today, DailyMax, out bool repaired);

        // 확인: 고쳤다고 알리고, 오늘은 다 쓴 것으로 보며 내일은 다시 채워진다.
        Assert.That(repaired, Is.True);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
        Assert.That(roulette.GetRemaining(Today.AddDays(1)), Is.EqualTo(3));
    }

    [Test]
    public void 날짜는_없고_쓴_횟수가_2인_저장_값을_Restore하면_오늘_남은_횟수는_3이다()
    {
        // 실행: 날짜 키만 없는 저장 값으로 복원한다.
        Roulette roulette = Roulette.Restore(2, false, LastSpinDate.None, Today, DailyMax, out bool repaired);

        // 확인: 고치지 않았고 한 번도 안 돌린 것으로 보아 최대 횟수다.
        Assert.That(repaired, Is.False);
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
    }

    [Test]
    public void 쓴_횟수가_음수인_저장_값을_Restore하면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: 깨짐 표시 없이 음수가 들어오면 막는다.
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Roulette.Restore(-1, false, LastSpinDate.From(Today), Today, DailyMax, out bool _));
    }

    [Test]
    public void 어제_23시_59분_59초에_세_번_돌린_룰렛은_오늘_0시_0분_0초에_남은_횟수가_3이다()
    {
        // 준비: 어제 23:59:59에 세 번 돌린다.
        Roulette roulette = CreateSpun(Yesterday.AddHours(23).AddMinutes(59).AddSeconds(59), 3);

        // 실행: 오늘 00:00:00의 남은 횟수를 읽는다.
        int remaining = roulette.GetRemaining(Today);

        // 확인: 날짜가 바뀌어 다시 채워진다.
        Assert.That(remaining, Is.EqualTo(3));
    }

    [Test]
    public void 오늘_0시_0분_1초에_세_번_돌린_룰렛은_같은_날_23시_59분_59초에_남은_횟수가_0이다()
    {
        // 준비: 오늘 00:00:01에 세 번 돌린다.
        Roulette roulette = CreateSpun(Today.AddSeconds(1), 3);

        // 실행: 같은 날 23:59:59의 남은 횟수를 읽는다.
        int remaining = roulette.GetRemaining(Today.AddDays(1).AddSeconds(-1));

        // 확인: 같은 날이라 채워지지 않는다.
        Assert.That(remaining, Is.EqualTo(0));
    }
}

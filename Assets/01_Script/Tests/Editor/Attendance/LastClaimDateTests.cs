using System;
using NUnit.Framework;

// 마지막 수령 날짜 값 객체가 "없음"과 "정상" 상태를 정해 둔 규칙대로 만들고 비교하는지 확인하는 테스트.
public class LastClaimDateTests
{
    // 정상

    [Test]
    public void None의_HasValue는_false다()
    {
        // 준비: "없음" 상태를 꺼낸다.
        LastClaimDate lastClaimDate = LastClaimDate.None;

        // 실행: 날짜가 있는지 읽는다.
        bool hasValue = lastClaimDate.HasValue;

        // 확인: 날짜가 없어야 한다.
        Assert.That(hasValue, Is.False);
    }

    [Test]
    public void 날짜_2026년_12월_8일_15시_30분_0초로_만들면_HasValue는_true다()
    {
        // 준비: 2026-12-08 15:30:00을 정한다.
        DateTime date = new DateTime(2026, 12, 8, 15, 30, 0);

        // 실행: 그 날짜로 만든다.
        LastClaimDate lastClaimDate = LastClaimDate.From(date);

        // 확인: 날짜가 있어야 한다.
        Assert.That(lastClaimDate.HasValue, Is.True);
    }

    [Test]
    public void 날짜_2026년_12월_8일_15시_30분_0초로_만들면_Date는_2026년_12월_8일_0시_0분_0초이다()
    {
        // 준비: 2026-12-08 15:30:00을 정한다.
        DateTime date = new DateTime(2026, 12, 8, 15, 30, 0);

        // 실행: 그 날짜로 만든다.
        LastClaimDate lastClaimDate = LastClaimDate.From(date);

        // 확인: 시각이 버려진 2026-12-08 00:00:00이어야 한다.
        Assert.That(lastClaimDate.Date, Is.EqualTo(new DateTime(2026, 12, 8)));
    }

    [Test]
    public void 같은_날_다른_시각_0시_0분_1초와_23시_59분_59초로_만든_두_값은_같다()
    {
        // 준비: 같은 날 00:00:01과 23:59:59로 두 값을 만든다.
        LastClaimDate early = LastClaimDate.From(new DateTime(2026, 12, 8, 0, 0, 1));
        LastClaimDate late = LastClaimDate.From(new DateTime(2026, 12, 8, 23, 59, 59));

        // 실행: 두 값을 비교한다.
        bool equal = early.Equals(late);

        // 확인: 같아야 한다.
        Assert.That(equal, Is.True);
    }

    // 경계

    [Test]
    public void default는_None과_같다()
    {
        // 준비: 기본값을 만든다.
        LastClaimDate defaultValue = default(LastClaimDate);

        // 실행: "없음" 상태와 비교한다.
        bool equal = defaultValue.Equals(LastClaimDate.None);

        // 확인: 같아야 한다.
        Assert.That(equal, Is.True);
    }

    [Test]
    public void 날짜_2026년_12월_8일_23시_59분_59초와_2026년_12월_9일_0시_0분_0초로_만든_두_값은_다르다()
    {
        // 준비: 하루 차이가 나는 두 값을 만든다.
        LastClaimDate before = LastClaimDate.From(new DateTime(2026, 12, 8, 23, 59, 59));
        LastClaimDate after = LastClaimDate.From(new DateTime(2026, 12, 9, 0, 0, 0));

        // 실행: 두 값을 비교한다.
        bool equal = before.Equals(after);

        // 확인: 달라야 한다.
        Assert.That(equal, Is.False);
    }

    // 예외

    [Test]
    public void None에서_Date를_읽으면_InvalidOperationException을_던진다()
    {
        // 준비: "없음" 상태를 꺼낸다.
        LastClaimDate lastClaimDate = LastClaimDate.None;

        // 실행·확인: 날짜를 읽으면 InvalidOperationException을 던져야 한다.
        Assert.Throws<InvalidOperationException>(() => _ = lastClaimDate.Date);
    }

    [Test]
    public void Broken의_IsBroken은_true다()
    {
        // 준비: "깨짐" 상태를 꺼낸다.
        LastClaimDate lastClaimDate = LastClaimDate.Broken;

        // 실행: 깨졌는지 읽는다.
        bool isBroken = lastClaimDate.IsBroken;

        // 확인: 깨짐이어야 한다.
        Assert.That(isBroken, Is.True);
    }

    [Test]
    public void Broken에서_Date를_읽으면_InvalidOperationException을_던진다()
    {
        // 준비: "깨짐" 상태를 꺼낸다.
        LastClaimDate lastClaimDate = LastClaimDate.Broken;

        // 실행·확인: 날짜를 읽으면 InvalidOperationException을 던져야 한다.
        Assert.Throws<InvalidOperationException>(() => _ = lastClaimDate.Date);
    }

    [Test]
    public void Broken과_None은_다르다()
    {
        // 준비: "깨짐"과 "없음"을 꺼낸다.
        LastClaimDate broken = LastClaimDate.Broken;
        LastClaimDate none = LastClaimDate.None;

        // 실행: 두 값을 비교한다.
        bool equal = broken.Equals(none);

        // 확인: 달라야 한다.
        Assert.That(equal, Is.False);
    }
}

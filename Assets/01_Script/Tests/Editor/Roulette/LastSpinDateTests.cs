using System;
using NUnit.Framework;

// 마지막으로 돌린 날짜 값 객체가 "없음", "정상", "깨짐" 상태를 규칙대로 만들고 비교하는지 확인하는 테스트.
public class LastSpinDateTests
{
    [Test]
    public void None의_HasValue와_IsBroken은_모두_false다()
    {
        // 준비: "없음" 상태를 꺼낸다.
        LastSpinDate lastSpinDate = LastSpinDate.None;

        // 실행과 확인: 날짜도 없고 깨지지도 않았다.
        Assert.That(lastSpinDate.HasValue, Is.False);
        Assert.That(lastSpinDate.IsBroken, Is.False);
    }

    [Test]
    public void default는_None과_같다()
    {
        // 실행과 확인: 기본값은 "없음"과 같은 값이다.
        Assert.That(default(LastSpinDate), Is.EqualTo(LastSpinDate.None));
    }

    [Test]
    public void Broken의_IsBroken은_true이고_HasValue는_false다()
    {
        // 준비: "깨짐" 상태를 꺼낸다.
        LastSpinDate lastSpinDate = LastSpinDate.Broken;

        // 실행과 확인: 깨졌고 날짜는 없다.
        Assert.That(lastSpinDate.IsBroken, Is.True);
        Assert.That(lastSpinDate.HasValue, Is.False);
    }

    [Test]
    public void None에서_Date를_읽으면_InvalidOperationException을_던진다()
    {
        // 실행과 확인: 날짜가 없는 상태에서 읽으면 예외가 난다.
        Assert.Throws<InvalidOperationException>(() => _ = LastSpinDate.None.Date);
    }

    [Test]
    public void Broken에서_Date를_읽으면_InvalidOperationException을_던진다()
    {
        // 실행과 확인: 깨진 상태에서 읽으면 예외가 난다.
        Assert.Throws<InvalidOperationException>(() => _ = LastSpinDate.Broken.Date);
    }

    [Test]
    public void 날짜_2026년_12월_9일_15시_30분으로_만들면_Date는_2026년_12월_9일_0시다()
    {
        // 실행: 시각이 섞인 날짜로 만든다.
        LastSpinDate lastSpinDate = LastSpinDate.From(new DateTime(2026, 12, 9, 15, 30, 0));

        // 확인: 시각을 버리고 날짜만 담는다.
        Assert.That(lastSpinDate.HasValue, Is.True);
        Assert.That(lastSpinDate.Date, Is.EqualTo(new DateTime(2026, 12, 9)));
    }

    [Test]
    public void 같은_날_다른_시각으로_만든_두_값은_같다()
    {
        // 준비: 같은 날 0시 0분 1초와 23시 59분 59초로 만든다.
        LastSpinDate early = LastSpinDate.From(new DateTime(2026, 12, 9, 0, 0, 1));
        LastSpinDate late = LastSpinDate.From(new DateTime(2026, 12, 9, 23, 59, 59));

        // 실행과 확인: 값과 해시가 같다.
        Assert.That(early == late, Is.True);
        Assert.That(early.GetHashCode(), Is.EqualTo(late.GetHashCode()));
    }

    [Test]
    public void 날짜_23시_59분_59초와_다음_날_0시로_만든_두_값은_다르다()
    {
        // 준비: 하루 차이 나는 두 값을 만든다.
        LastSpinDate before = LastSpinDate.From(new DateTime(2026, 12, 8, 23, 59, 59));
        LastSpinDate after = LastSpinDate.From(new DateTime(2026, 12, 9, 0, 0, 0));

        // 실행과 확인: 다른 값이다.
        Assert.That(before != after, Is.True);
    }

    [Test]
    public void None_Broken_정상은_서로_다르다()
    {
        // 준비: 세 상태를 하나씩 만든다.
        LastSpinDate none = LastSpinDate.None;
        LastSpinDate broken = LastSpinDate.Broken;
        LastSpinDate valid = LastSpinDate.From(new DateTime(2026, 12, 9));

        // 실행과 확인: 어느 둘도 같지 않다.
        Assert.That(none, Is.Not.EqualTo(broken));
        Assert.That(none, Is.Not.EqualTo(valid));
        Assert.That(broken, Is.Not.EqualTo(valid));
    }
}

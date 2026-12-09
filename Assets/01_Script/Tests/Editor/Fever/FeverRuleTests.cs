using System;
using System.Collections.Generic;
using NUnit.Framework;

// 피버 규칙 값의 검사와 보관을 확인하는 테스트.
public class FeverRuleTests
{
    [Test]
    public void Validate는_값_30_8_2이면_빈_목록이다()
    {
        // 실행: 정상 값을 검사한다.
        IReadOnlyList<string> errors = FeverRule.Validate(30, 8f, 2);

        // 확인: 항목이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void ClicksToFever는_값_30_8_2로_만들면_30이다()
    {
        // 준비와 실행: 규칙 (30, 8, 2)를 만든다.
        FeverRule rule = new FeverRule(30, 8f, 2);

        // 확인: 30이어야 한다.
        Assert.That(rule.ClicksToFever, Is.EqualTo(30));
    }

    [Test]
    public void Duration은_값_30_8_2로_만들면_8이다()
    {
        // 준비와 실행: 규칙 (30, 8, 2)를 만든다.
        FeverRule rule = new FeverRule(30, 8f, 2);

        // 확인: 8이어야 한다.
        Assert.That(rule.Duration, Is.EqualTo(8f).Within(1e-9));
    }

    [Test]
    public void DamageMultiplier는_값_30_8_2로_만들면_2다()
    {
        // 준비와 실행: 규칙 (30, 8, 2)를 만든다.
        FeverRule rule = new FeverRule(30, 8f, 2);

        // 확인: 2여야 한다.
        Assert.That(rule.DamageMultiplier, Is.EqualTo(2).Within(1e-9));
    }

    [Test]
    public void Validate는_값_30_8_0_5이면_빈_목록이다()
    {
        // 실행: 1 미만 배율을 검사한다.
        IReadOnlyList<string> errors = FeverRule.Validate(30, 8f, 0.5);

        // 확인: 항목이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void Validate는_값_1_0_01_0_01이면_빈_목록이다()
    {
        // 실행: 0 바로 위 값을 검사한다.
        IReadOnlyList<string> errors = FeverRule.Validate(1, 0.01f, 0.01);

        // 확인: 항목이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void Validate는_값_30_0_2이면_Duration_하나만_알린다()
    {
        // 실행: 지속 시간 0을 검사한다.
        IReadOnlyList<string> errors = FeverRule.Validate(30, 0f, 2);

        // 확인: 항목이 하나이고 Duration이 들어 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("Duration"));
    }

    [Test]
    public void 생성자는_값_30_8_0_5로_만들어도_예외가_나지_않는다()
    {
        // 실행·확인: 1 미만 배율로 만들어도 예외가 없어야 한다.
        Assert.DoesNotThrow(() => new FeverRule(30, 8f, 0.5));
    }

    [Test]
    public void Validate는_값_0_8_2이면_ClicksToFever_하나만_알린다()
    {
        // 실행: 클릭 수 0을 검사한다.
        IReadOnlyList<string> errors = FeverRule.Validate(0, 8f, 2);

        // 확인: 항목이 하나이고 ClicksToFever가 들어 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("ClicksToFever"));
    }

    [Test]
    public void Validate는_값_0_0_0이면_세_항목을_모두_알린다()
    {
        // 실행: 모두 0인 값을 검사한다.
        IReadOnlyList<string> errors = FeverRule.Validate(0, 0f, 0);

        // 확인: 항목이 세 개여야 한다.
        Assert.That(errors, Has.Count.EqualTo(3));
    }

    [Test]
    public void Validate는_값_30_8_마이너스_1이면_DamageMultiplier_하나만_알린다()
    {
        // 실행: 음수 배율을 검사한다.
        IReadOnlyList<string> errors = FeverRule.Validate(30, 8f, -1);

        // 확인: 항목이 하나이고 DamageMultiplier가 들어 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain("DamageMultiplier"));
    }

    [Test]
    public void 생성자는_값_30_마이너스_1_2이면_Duration이_든_ArgumentException을_던진다()
    {
        // 실행·확인: 음수 지속 시간으로 만들면 Duration이 든 ArgumentException이 나야 한다.
        ArgumentException ex = Assert.Throws<ArgumentException>(() => new FeverRule(30, -1f, 2));
        Assert.That(ex.Message, Does.Contain("Duration"));
    }

    [Test]
    public void 생성자는_값_0_0_0이면_세_항목_이름이_모두_든_ArgumentException을_던진다()
    {
        // 실행·확인: 모두 0이면 세 항목 이름이 든 ArgumentException 하나가 나야 한다.
        ArgumentException ex = Assert.Throws<ArgumentException>(() => new FeverRule(0, 0f, 0));
        Assert.That(ex.Message, Does.Contain("ClicksToFever").And.Contain("Duration").And.Contain("DamageMultiplier"));
    }
}

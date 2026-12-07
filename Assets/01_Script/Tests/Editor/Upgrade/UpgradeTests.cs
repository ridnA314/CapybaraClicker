using System;
using NUnit.Framework;

// 업그레이드 엔티티가 정해 둔 규칙대로 비용·효과를 계산하고 레벨을 올리는지 확인하는 테스트.
// 기획 값은 UpgradeSpec의 기본값(기본 비용 10, 비용 증가율 1.15, 레벨당 효과 1, 최대 레벨 100)을 쓴다.
public class UpgradeTests
{
    [Test]
    public void 레벨_0이면_비용은_기본_비용이다()
    {
        // 준비: 레벨 0인 업그레이드를 만든다.
        UpgradeSpec spec = new UpgradeSpec();
        Upgrade upgrade = new Upgrade(spec, 0);

        // 실행: 비용을 읽는다.
        double cost = upgrade.Cost.Amount;

        // 확인: 기본 비용과 같아야 한다.
        Assert.That(cost, Is.EqualTo(spec.BaseCost));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨 0인 업그레이드와 그때의 비용을 둔다.
        UpgradeSpec spec = new UpgradeSpec();
        Upgrade upgrade = new Upgrade(spec, 0);
        double costBefore = upgrade.Cost.Amount;

        // 실행: 레벨을 하나 올린 뒤 비용을 읽는다.
        upgrade.TryLevelUp();
        double costAfter = upgrade.Cost.Amount;

        // 확인: 올리기 전 비용에 비용 증가율을 곱한 값이어야 한다.
        Assert.That(costAfter, Is.EqualTo(costBefore * spec.CostGrowthRate).Within(1e-9));
    }

    [Test]
    public void 레벨이_3이면_효과는_레벨당_효과의_3배다()
    {
        // 준비: 레벨 3인 업그레이드를 만든다.
        UpgradeSpec spec = new UpgradeSpec();
        Upgrade upgrade = new Upgrade(spec, 3);

        // 실행: 효과를 읽는다.
        double effect = upgrade.Effect;

        // 확인: 레벨당 효과 × 3이어야 한다.
        Assert.That(effect, Is.EqualTo(spec.EffectPerLevel * 3).Within(1e-9));
    }

    [Test]
    public void 최대_레벨이면_레벨이_오르지_않는다()
    {
        // 준비: 최대 레벨인 업그레이드를 만든다.
        UpgradeSpec spec = new UpgradeSpec();
        Upgrade upgrade = new Upgrade(spec, spec.MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 최대 레벨에 그대로 있어야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(spec.MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 준비: 기획 값을 만든다.
        UpgradeSpec spec = new UpgradeSpec();

        // 실행: 레벨 -1로 업그레이드를 만든다.
        TestDelegate create = () => new Upgrade(spec, -1);

        // 확인: 레벨이 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 준비: 기획 값을 만든다.
        UpgradeSpec spec = new UpgradeSpec();

        // 실행: 최대 레벨보다 하나 큰 레벨로 업그레이드를 만든다.
        TestDelegate create = () => new Upgrade(spec, spec.MaxLevel + 1);

        // 확인: 레벨이 범위를 벗어났다는 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(create);
    }
}

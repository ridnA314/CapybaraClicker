using System;
using System.Collections.Generic;
using NUnit.Framework;

// 룰렛 표가 가중치로 칸을 고르고 칸 보상을 젬으로 내어 주는지 확인하는 테스트.
// "기획 값 표"는 젬 1/2/3/5/10/30, 가중치 35/25/18/12/7/3, 최대 3회, 회전 4초, 최소 5바퀴다.
public class RouletteTableTests
{
    // 수량과 가중치 목록으로 룰렛 표를 만든다.
    private static RouletteTable CreateTable(double[] amounts, int[] weights)
    {
        // 칸마다 수량과 가중치를 넣은 기획 값 목록을 만든다.
        List<RouletteSlotSpec> slots = new List<RouletteSlotSpec>();
        for (int i = 0; i < amounts.Length; i++)
        {
            slots.Add(new RouletteSlotSpec(amounts[i], weights[i]));
        }

        // 나머지 기획 값과 함께 표를 만든다.
        return new RouletteTable(slots, 3, 4f, 5);
    }

    // 기획 값 표를 만든다.
    private static RouletteTable CreatePlannedTable()
    {
        // 확정 기획 값으로 만든다.
        return CreateTable(new double[] { 1, 2, 3, 5, 10, 30 }, new[] { 35, 25, 18, 12, 7, 3 });
    }

    [TestCase(0, 0)]
    [TestCase(34, 0)]
    [TestCase(35, 1)]
    [TestCase(59, 1)]
    [TestCase(60, 2)]
    [TestCase(77, 2)]
    [TestCase(78, 3)]
    [TestCase(89, 3)]
    [TestCase(90, 4)]
    [TestCase(96, 4)]
    [TestCase(97, 5)]
    [TestCase(99, 5)]
    public void 가중치_35_25_18_12_7_3인_표에서_roll의_칸을_고른다(int roll, int expectedSlot)
    {
        // 준비: 기획 값 표를 만든다.
        RouletteTable table = CreatePlannedTable();

        // 실행: roll로 칸을 고른다.
        int slot = table.PickSlot(roll);

        // 확인: 누적 가중치 구간에 맞는 칸이다.
        Assert.That(slot, Is.EqualTo(expectedSlot));
    }

    [Test]
    public void 가중치_0_0_0_0_1_0인_표에서_PickSlot_0은_칸_4다()
    {
        // 준비: 칸 4에만 가중치가 있는 표를 만든다.
        RouletteTable table = CreateTable(new double[] { 1, 2, 3, 5, 10, 30 }, new[] { 0, 0, 0, 0, 1, 0 });

        // 실행: roll 0으로 칸을 고른다.
        int slot = table.PickSlot(0);

        // 확인: 가중치 0인 칸은 건너뛰고 칸 4다.
        Assert.That(slot, Is.EqualTo(4));
    }

    [TestCase(-1)]
    [TestCase(100)]
    public void 가중치_합이_100인_표에서_범위_밖_roll은_예외가_난다(int roll)
    {
        // 준비: 가중치 합이 100인 기획 값 표를 만든다.
        RouletteTable table = CreatePlannedTable();

        // 실행과 확인: 범위 밖 roll은 예외가 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.PickSlot(roll));
    }

    [Test]
    public void 기획_값_표의_GetReward_5는_젬_30이다()
    {
        // 준비: 기획 값 표를 만든다.
        RouletteTable table = CreatePlannedTable();

        // 실행: 칸 5의 보상을 읽는다.
        Currency reward = table.GetReward(5);

        // 확인: 젬 30이다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 30)));
    }

    [Test]
    public void 기획_값_표의_TotalWeight는_100이다()
    {
        // 준비: 기획 값 표를 만든다.
        RouletteTable table = CreatePlannedTable();

        // 실행과 확인: 가중치 합은 100이다.
        Assert.That(table.TotalWeight, Is.EqualTo(100));
    }

    [Test]
    public void 칸_6개와_모든_값이_정상인_표는_예외_없이_만들어진다()
    {
        // 실행과 확인: 기획 값 표를 만들어도 예외가 없다.
        Assert.DoesNotThrow(() => CreatePlannedTable());
    }

    [Test]
    public void 칸_5개에_수량_0과_음수_가중치가_섞인_표는_세_항목을_모두_적은_ArgumentException을_던진다()
    {
        // 준비: 칸 5개, 칸 1의 수량 0, 칸 2의 가중치 -1인 목록을 만든다.
        List<RouletteSlotSpec> slots = new List<RouletteSlotSpec>
        {
            new RouletteSlotSpec(1, 35),
            new RouletteSlotSpec(0, 25),
            new RouletteSlotSpec(3, -1),
            new RouletteSlotSpec(5, 12),
            new RouletteSlotSpec(10, 7),
        };

        // 실행: 표를 만든다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RouletteTable(slots, 3, 4f, 5));

        // 확인: 칸 수, 수량, 가중치가 예외 하나에 모두 적혀 있다.
        Assert.That(exception.Message, Does.Contain("칸 수"));
        Assert.That(exception.Message, Does.Contain("칸 1의 수량"));
        Assert.That(exception.Message, Does.Contain("칸 2의 가중치"));
    }

    [Test]
    public void 가중치가_모두_0인_표는_가중치_합을_알리는_ArgumentException을_던진다()
    {
        // 실행: 가중치가 모두 0인 표를 만든다.
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => CreateTable(new double[] { 1, 2, 3, 5, 10, 30 }, new[] { 0, 0, 0, 0, 0, 0 }));

        // 확인: 가중치 합을 알린다.
        Assert.That(exception.Message, Does.Contain("가중치 합"));
    }

    [Test]
    public void 최대_횟수_0_회전_시간_0_최소_바퀴_수_0인_표는_세_항목을_모두_알린다()
    {
        // 준비: 칸은 기획 값 그대로 둔다.
        List<RouletteSlotSpec> slots = new List<RouletteSlotSpec>();
        double[] amounts = { 1, 2, 3, 5, 10, 30 };
        int[] weights = { 35, 25, 18, 12, 7, 3 };
        for (int i = 0; i < amounts.Length; i++)
        {
            slots.Add(new RouletteSlotSpec(amounts[i], weights[i]));
        }

        // 실행: 최대 횟수, 회전 시간, 최소 바퀴 수를 모두 0으로 표를 만든다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RouletteTable(slots, 0, 0f, 0));

        // 확인: 세 항목이 예외 하나에 모두 적혀 있다.
        Assert.That(exception.Message, Does.Contain("하루 최대 횟수"));
        Assert.That(exception.Message, Does.Contain("회전 시간"));
        Assert.That(exception.Message, Does.Contain("최소 바퀴 수"));
    }
}

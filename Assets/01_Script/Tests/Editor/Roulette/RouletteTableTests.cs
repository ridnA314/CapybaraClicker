using System;
using System.Collections.Generic;
using NUnit.Framework;

// 룰렛 표가 가중치로 칸을 고르고 칸 보상을 젬으로 내어 주는지 확인하는 테스트.
// "기획 값 표"는 젬 1/2/3/5/10/30, 가중치 35/25/18/12/7/3, 최대 3회, 회전 4초, 최소 5바퀴다.
public class RouletteTableTests
{
    // 기획 값의 칸 수량.
    private static readonly double[] PlannedAmounts = { 1, 2, 3, 5, 10, 30 };

    // 기획 값의 칸 가중치.
    private static readonly int[] PlannedWeights = { 35, 25, 18, 12, 7, 3 };

    // 수량과 가중치 목록, 나머지 기획 값으로 룰렛 표를 만든다. 나머지 값을 주지 않으면 최대 3회, 4초, 5바퀴다.
    private static RouletteTable CreateTable(double[] amounts, int[] weights, int dailyMaxCount = 3, float spinDuration = 4f, int minTurns = 5)
    {
        // 칸마다 수량과 가중치를 넣은 기획 값 목록을 만든다.
        List<RouletteSlotSpec> slots = new List<RouletteSlotSpec>();
        for (int i = 0; i < amounts.Length; i++)
        {
            slots.Add(new RouletteSlotSpec(amounts[i], weights[i]));
        }

        // 나머지 기획 값과 함께 표를 만든다.
        return new RouletteTable(slots, dailyMaxCount, spinDuration, minTurns);
    }

    // 기획 값 표를 만든다.
    private static RouletteTable CreatePlannedTable()
    {
        // 확정 기획 값으로 만든다.
        return CreateTable(PlannedAmounts, PlannedWeights);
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
        RouletteTable table = CreateTable(PlannedAmounts, new[] { 0, 0, 0, 0, 1, 0 });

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
            () => CreateTable(PlannedAmounts, new[] { 0, 0, 0, 0, 0, 0 }));

        // 확인: 가중치 합을 알린다.
        Assert.That(exception.Message, Does.Contain("가중치 합"));
    }

    [Test]
    public void 최대_횟수_0_회전_시간_0_최소_바퀴_수_0인_표는_세_항목을_모두_알린다()
    {
        // 실행: 칸은 기획 값 그대로 두고 최대 횟수, 회전 시간, 최소 바퀴 수를 모두 0으로 표를 만든다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => CreateTable(PlannedAmounts, PlannedWeights, 0, 0f, 0));

        // 확인: 세 항목이 예외 하나에 모두 적혀 있다.
        Assert.That(exception.Message, Does.Contain("하루 최대 횟수"));
        Assert.That(exception.Message, Does.Contain("회전 시간"));
        Assert.That(exception.Message, Does.Contain("최소 바퀴 수"));
    }

    [Test]
    public void 칸_목록이_null이면_ArgumentNullException을_던진다()
    {
        // 실행과 확인: 칸 목록 없이 표를 만들 수 없다.
        Assert.Throws<ArgumentNullException>(() => new RouletteTable(null, 3, 4f, 5));
    }

    [Test]
    public void 칸_3이_null인_표는_칸_3이_비어_있다고_알린다()
    {
        // 준비: 칸 3만 비운 목록을 만든다.
        List<RouletteSlotSpec> slots = new List<RouletteSlotSpec>
        {
            new RouletteSlotSpec(1, 35),
            new RouletteSlotSpec(2, 25),
            new RouletteSlotSpec(3, 18),
            null,
            new RouletteSlotSpec(10, 7),
            new RouletteSlotSpec(30, 3),
        };

        // 실행: 표를 만든다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new RouletteTable(slots, 3, 4f, 5));

        // 확인: 비어 있는 칸을 알린다.
        Assert.That(exception.Message, Does.Contain("칸 3이 비어 있습니다"));
    }

    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    [TestCase(-1d)]
    public void 칸_2의_수량이_유한한_양수가_아니면_칸_2의_수량을_알린다(double amount)
    {
        // 준비: 칸 2의 수량만 바꾼다.
        double[] amounts = { 1, 2, amount, 5, 10, 30 };

        // 실행: 표를 만든다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => CreateTable(amounts, PlannedWeights));

        // 확인: 칸 2의 수량을 알린다.
        Assert.That(exception.Message, Does.Contain("칸 2의 수량"));
    }

    [Test]
    public void 가중치_합이_int_최댓값을_넘으면_가중치_합_상한을_알린다()
    {
        // 준비: 두 칸에 int 최댓값을 넣어 합이 넘치게 한다.
        int[] weights = { int.MaxValue, int.MaxValue, 0, 0, 0, 0 };

        // 실행: 표를 만든다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => CreateTable(PlannedAmounts, weights));

        // 확인: 가중치 합의 상한을 알린다.
        Assert.That(exception.Message, Does.Contain($"{int.MaxValue} 이하"));
    }
}

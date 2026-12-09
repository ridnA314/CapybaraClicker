using NUnit.Framework;

// 휠이 멈출 목표 각도가 목표 칸 가운데이고, 최소 바퀴 수 이상 한 방향으로만 도는지 확인하는 테스트.
// 칸은 6개, 칸 0의 가운데는 30°, 칸 간격은 60°, 최소 바퀴 수는 5다.
public class UI_RouletteWheelTests
{
    // 칸 수.
    private const int SlotCount = 6;

    // 최소 바퀴 수.
    private const int MinTurns = 5;

    // 칸 0의 가운데 각도.
    private const float FirstSlotAngle = 30f;

    // 각도 비교 허용 오차.
    private const float Tolerance = 0.001f;

    [TestCase(0, 30f)]
    [TestCase(1, 90f)]
    [TestCase(2, 150f)]
    [TestCase(3, 210f)]
    [TestCase(4, 270f)]
    [TestCase(5, 330f)]
    public void 현재_각도_0에서_목표_각도를_360으로_나눈_나머지는_칸_가운데다(int slot, float expectedCenter)
    {
        // 실행: 현재 각도 0에서 목표 각도를 구한다.
        float target = UI_RouletteWheel.CalculateTargetAngle(0f, slot, SlotCount, MinTurns, FirstSlotAngle);

        // 확인: 360으로 나눈 나머지가 그 칸의 가운데 각도다.
        Assert.That(target % 360f, Is.EqualTo(expectedCenter).Within(Tolerance));
    }

    [TestCase(0)]
    [TestCase(3)]
    [TestCase(5)]
    public void 현재_각도_0에서_도는_각도는_5바퀴_이상_6바퀴_미만이다(int slot)
    {
        // 실행: 현재 각도 0에서 목표 각도를 구한다.
        float target = UI_RouletteWheel.CalculateTargetAngle(0f, slot, SlotCount, MinTurns, FirstSlotAngle);

        // 확인: 5 × 360 이상, 6 × 360 미만이다.
        Assert.That(target, Is.GreaterThanOrEqualTo(5 * 360f));
        Assert.That(target, Is.LessThan(6 * 360f));
    }

    [TestCase(0)]
    [TestCase(2)]
    [TestCase(4)]
    public void 지난번에_멈춘_각도_1830에서_다음_목표_각도는_현재보다_크다(int slot)
    {
        // 준비: 지난번에 멈춘 각도를 정한다.
        float current = 1830f;

        // 실행: 다음 목표 각도를 구한다.
        float target = UI_RouletteWheel.CalculateTargetAngle(current, slot, SlotCount, MinTurns, FirstSlotAngle);

        // 확인: 한 방향으로만 돌아 현재 각도보다 크다.
        Assert.That(target, Is.GreaterThan(current));
    }

    [Test]
    public void 현재_각도가_이미_목표_칸_가운데이면_정확히_5바퀴를_돈다()
    {
        // 준비: 칸 2의 가운데(150°)를 현재 각도로 둔다.
        float current = 150f;

        // 실행: 칸 2를 목표로 각도를 구한다.
        float target = UI_RouletteWheel.CalculateTargetAngle(current, 2, SlotCount, MinTurns, FirstSlotAngle);

        // 확인: 정확히 1800°를 더 돈다.
        Assert.That(target - current, Is.EqualTo(1800f).Within(Tolerance));
    }

    [TestCase(0, 30f)]
    [TestCase(4, 270f)]
    [TestCase(5, 330f)]
    public void 한_바퀴_안으로_줄인_현재_각도_330에서_목표_각도는_5바퀴_이상_6바퀴_미만_더_돌아_칸_가운데에_멈춘다(int slot, float expectedCenter)
    {
        // 준비: Spin이 실제로 넣는 것처럼 0 이상 360 미만으로 줄인 현재 각도를 둔다.
        float current = 330f;

        // 실행: 목표 각도를 구한다.
        float target = UI_RouletteWheel.CalculateTargetAngle(current, slot, SlotCount, MinTurns, FirstSlotAngle);

        // 확인: 5바퀴 이상 6바퀴 미만을 더 돌고, 멈춘 자리가 칸 가운데다.
        Assert.That(target - current, Is.GreaterThanOrEqualTo(5 * 360f));
        Assert.That(target - current, Is.LessThan(6 * 360f));
        Assert.That(target % 360f, Is.EqualTo(expectedCenter).Within(Tolerance));
    }
}

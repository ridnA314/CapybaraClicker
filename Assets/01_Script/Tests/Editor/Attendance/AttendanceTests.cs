using NUnit.Framework;

// 출석 엔티티가 정해 둔 규칙대로 동작하는지 확인하는 테스트.
public class AttendanceTests
{
    [Test]
    public void SlotCount를_읽으면_7이다()
    {
        // 준비: 한 회차의 칸 수는 프리팹의 Slot1~Slot7과 같아야 한다.
        int expected = 7;

        // 실행: 한 회차의 칸 수를 읽는다.
        int slotCount = Attendance.SlotCount;

        // 확인: 7이어야 한다.
        Assert.That(slotCount, Is.EqualTo(expected));
    }
}

using System;
using System.Collections.Generic;
using NUnit.Framework;

// 출석 엔티티가 정해 둔 규칙대로 동작하는지 확인하는 테스트.
// "오늘"은 2026-12-08 00:00:00이다.
public class AttendanceTests
{
    // 테스트에서 쓰는 오늘 날짜.
    private static readonly DateTime Today = new DateTime(2026, 12, 8);

    // 테스트에서 쓰는 어제 날짜.
    private static readonly DateTime Yesterday = new DateTime(2026, 12, 7);

    // 테스트에서 쓰는 내일 날짜.
    private static readonly DateTime Tomorrow = new DateTime(2026, 12, 9);

    // 오늘 1일차를 받은 출석을 만든다.
    private static Attendance CreateClaimedToday()
    {
        // 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 오늘 1일차를 받는다.
        attendance.TryClaim(Today, out _);

        // 받은 뒤의 출석을 돌려준다.
        return attendance;
    }

    // 칸 1~6(2~7일차)의 오늘 표시 상태를 모은다.
    private static List<AttendanceSlotState> GetSecondToLastSlotStates(Attendance attendance)
    {
        // 상태를 모을 목록을 만든다.
        List<AttendanceSlotState> states = new List<AttendanceSlotState>();

        // 칸 1부터 마지막 칸까지 오늘 기준 상태를 담는다.
        for (int slot = 1; slot < Attendance.SlotCount; slot++)
        {
            states.Add(attendance.GetSlotState(slot, Today));
        }

        // 모은 상태를 돌려준다.
        return states;
    }

    // 어제 1일차를 받은 출석을 만든다.
    private static Attendance CreateClaimedYesterday()
    {
        // 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 어제 1일차를 받는다.
        attendance.TryClaim(Yesterday, out _);

        // 받은 뒤의 출석을 돌려준다.
        return attendance;
    }

    // 내일 1일차를 받은(시계를 되돌린) 출석을 만든다.
    private static Attendance CreateClaimedTomorrow()
    {
        // 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 내일 1일차를 받는다.
        attendance.TryClaim(Tomorrow, out _);

        // 받은 뒤의 출석을 돌려준다.
        return attendance;
    }

    // 칸 0~6(1~7일차)의 오늘 표시 상태를 모은다.
    private static List<AttendanceSlotState> GetAllSlotStates(Attendance attendance)
    {
        // 상태를 모을 목록을 만든다.
        List<AttendanceSlotState> states = new List<AttendanceSlotState>();

        // 칸 0부터 마지막 칸까지 오늘 기준 상태를 담는다.
        for (int slot = 0; slot < Attendance.SlotCount; slot++)
        {
            states.Add(attendance.GetSlotState(slot, Today));
        }

        // 모은 상태를 돌려준다.
        return states;
    }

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

    // 정상

    [Test]
    public void 새로_만들면_ClaimedCount는_0이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 받은 총 일수를 읽는다.
        int claimedCount = attendance.ClaimedCount;

        // 확인: 0이어야 한다.
        Assert.That(claimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 새로_만들면_LastClaimDate_HasValue는_false다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 마지막 수령 날짜가 있는지 읽는다.
        bool hasValue = attendance.LastClaimDate.HasValue;

        // 확인: 날짜가 없어야 한다.
        Assert.That(hasValue, Is.False);
    }

    [Test]
    public void 한_번도_받지_않았으면_NextSlot은_0_1일차이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 다음에 받을 칸 번호를 읽는다.
        int nextSlot = attendance.NextSlot;

        // 확인: 1일차 칸(0)이어야 한다.
        Assert.That(nextSlot, Is.EqualTo(0));
    }

    [Test]
    public void 한_번도_받지_않았으면_오늘_true다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 한_번도_받지_않았으면_오늘_받을_때_true를_돌려준다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 받는다.
        bool claimed = attendance.TryClaim(Today, out _);

        // 확인: 성공해야 한다.
        Assert.That(claimed, Is.True);
    }

    [Test]
    public void 한_번도_받지_않았으면_오늘_받은_뒤_ClaimedCount는_1이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out _);

        // 확인: 받은 총 일수가 1이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 한_번도_받지_않았으면_오늘_받은_뒤_LastClaimDate_Date는_오늘이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out _);

        // 확인: 마지막 수령 날짜가 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate.Date, Is.EqualTo(Today));
    }

    [Test]
    public void 한_번도_받지_않았으면_오늘_받을_때_slot으로_0_1일차을_돌려준다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 받고 받은 칸 번호를 얻는다.
        attendance.TryClaim(Today, out int slot);

        // 확인: 1일차 칸(0)이어야 한다.
        Assert.That(slot, Is.EqualTo(0));
    }

    [Test]
    public void 오늘_1일차를_받았으면_NextSlot은_1이다()
    {
        // 준비: 오늘 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedToday();

        // 실행: 다음에 받을 칸 번호를 읽는다.
        int nextSlot = attendance.NextSlot;

        // 확인: 2일차 칸(1)이어야 한다.
        Assert.That(nextSlot, Is.EqualTo(1));
    }

    [Test]
    public void 한_번도_받지_않았으면_오늘_칸_0_1일차은_Ready다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 기준 칸 0의 상태를 읽는다.
        AttendanceSlotState state = attendance.GetSlotState(0, Today);

        // 확인: Ready여야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void 오늘_1일차를_받았으면_오늘_칸_0_1일차은_Done이다()
    {
        // 준비: 오늘 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedToday();

        // 실행: 오늘 기준 칸 0의 상태를 읽는다.
        AttendanceSlotState state = attendance.GetSlotState(0, Today);

        // 확인: Done이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Done));
    }

    // 경계

    [Test]
    public void 한_번도_받지_않았으면_오늘_칸_1부터_6_2부터_7일차은_모두_Wait다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 기준 칸 1~6의 상태를 모은다.
        List<AttendanceSlotState> states = GetSecondToLastSlotStates(attendance);

        // 확인: 모두 Wait여야 한다.
        Assert.That(states, Has.All.EqualTo(AttendanceSlotState.Wait));
    }

    [Test]
    public void 오늘_1일차를_받았으면_오늘_칸_1부터_6_2부터_7일차은_모두_Wait다()
    {
        // 준비: 오늘 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedToday();

        // 실행: 오늘 기준 칸 1~6의 상태를 모은다.
        List<AttendanceSlotState> states = GetSecondToLastSlotStates(attendance);

        // 확인: 모두 Wait여야 한다.
        Assert.That(states, Has.All.EqualTo(AttendanceSlotState.Wait));
    }

    [Test]
    public void 오늘_0시_0분_1초에_받았으면_같은_날_23시_59분_59초에_false다()
    {
        // 준비: 오늘 00:00:01에 받은 출석을 만든다.
        Attendance attendance = new Attendance();
        attendance.TryClaim(new DateTime(2026, 12, 8, 0, 0, 1), out _);

        // 실행: 같은 날 23:59:59에 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 8, 23, 59, 59));

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 오늘_23시_59분_59초에_받았으면_같은_날_0시_0분_1초에_false다()
    {
        // 준비: 오늘 23:59:59에 받은 출석을 만든다.
        Attendance attendance = new Attendance();
        attendance.TryClaim(new DateTime(2026, 12, 8, 23, 59, 59), out _);

        // 실행: 같은 날 00:00:01에 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 8, 0, 0, 1));

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 오늘_23시_59분_59초에_받으면_LastClaimDate_Date는_오늘_0시_0분_0초이다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 23:59:59에 받는다.
        attendance.TryClaim(new DateTime(2026, 12, 8, 23, 59, 59), out _);

        // 확인: 마지막 수령 날짜는 시각 없이 오늘 00:00:00이어야 한다.
        Assert.That(attendance.LastClaimDate.Date, Is.EqualTo(Today));
    }

    [Test]
    public void 칸_번호가_SlotCount_7이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행·확인: 칸 7의 상태를 읽으면 ArgumentOutOfRangeException을 던져야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetSlotState(Attendance.SlotCount, Today));
    }

    // 예외

    [Test]
    public void 오늘_1일차를_받았으면_같은_날_false다()
    {
        // 준비: 오늘 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedToday();

        // 실행: 같은 날 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 오늘_이미_받았으면_같은_날_다시_받을_때_false를_돌려준다()
    {
        // 준비: 오늘 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedToday();

        // 실행: 같은 날 다시 받는다.
        bool claimed = attendance.TryClaim(Today, out _);

        // 확인: 실패해야 한다.
        Assert.That(claimed, Is.False);
    }

    [Test]
    public void 오늘_이미_받았으면_같은_날_다시_받아도_ClaimedCount는_1_그대로다()
    {
        // 준비: 오늘 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedToday();

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(Today, out _);

        // 확인: 받은 총 일수는 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 오늘_이미_받았으면_같은_날_다시_받아도_LastClaimDate는_오늘_그대로다()
    {
        // 준비: 오늘 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedToday();

        // 실행: 같은 날 다시 받는다.
        attendance.TryClaim(Today, out _);

        // 확인: 마지막 수령 날짜는 오늘 그대로여야 한다.
        Assert.That(attendance.LastClaimDate.Date, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_이미_받았으면_같은_날_다시_받을_때_slot은_마이너스_1이다()
    {
        // 준비: 오늘 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedToday();

        // 실행: 같은 날 다시 받고 받은 칸 번호를 얻는다.
        attendance.TryClaim(Today, out int slot);

        // 확인: 칸 번호는 -1이어야 한다.
        Assert.That(slot, Is.EqualTo(-1));
    }

    [Test]
    public void 칸_번호가_마이너스_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행·확인: 칸 -1의 상태를 읽으면 ArgumentOutOfRangeException을 던져야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => attendance.GetSlotState(-1, Today));
    }

    // 이슈 3 정상

    [Test]
    public void 복원_생성자는_3_어제로_만들면_ClaimedCount는_3이다()
    {
        // 준비: 받은 총 일수 3, 마지막 수령 날짜 어제로 출석을 복원한다.
        Attendance attendance = new Attendance(3, LastClaimDate.From(Yesterday));

        // 실행: 받은 총 일수를 읽는다.
        int claimedCount = attendance.ClaimedCount;

        // 확인: 3이어야 한다.
        Assert.That(claimedCount, Is.EqualTo(3));
    }

    [Test]
    public void 복원_생성자는_3_어제로_만들면_LastClaimDate_Date는_어제다()
    {
        // 준비: 받은 총 일수 3, 마지막 수령 날짜 어제로 출석을 복원한다.
        Attendance attendance = new Attendance(3, LastClaimDate.From(Yesterday));

        // 실행: 마지막 수령 날짜를 읽는다.
        DateTime date = attendance.LastClaimDate.Date;

        // 확인: 어제여야 한다.
        Assert.That(date, Is.EqualTo(Yesterday));
    }

    [Test]
    public void 어제_1일차를_받았으면_오늘_true다()
    {
        // 준비: 어제 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedYesterday();

        // 실행: 오늘 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 어제_1일차를_받았으면_NextSlot은_1_2일차이다()
    {
        // 준비: 어제 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedYesterday();

        // 실행: 다음에 받을 칸 번호를 읽는다.
        int nextSlot = attendance.NextSlot;

        // 확인: 2일차 칸(1)이어야 한다.
        Assert.That(nextSlot, Is.EqualTo(1));
    }

    [Test]
    public void 어제_1일차를_받았으면_오늘_받을_때_slot으로_1_2일차을_돌려준다()
    {
        // 준비: 어제 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedYesterday();

        // 실행: 오늘 받고 받은 칸 번호를 얻는다.
        attendance.TryClaim(Today, out int slot);

        // 확인: 2일차 칸(1)이어야 한다.
        Assert.That(slot, Is.EqualTo(1));
    }

    [Test]
    public void TryClaim은_2026_12_04에_1일차를_받고_사흘_동안_접속하지_않았으면_오늘_받을_때_slot으로_1_2일차을_돌려준다()
    {
        // 준비: 2026-12-04에 1일차를 받은 출석을 만든다.
        Attendance attendance = new Attendance();
        attendance.TryClaim(new DateTime(2026, 12, 4), out _);

        // 실행: 오늘 받고 받은 칸 번호를 얻는다.
        attendance.TryClaim(Today, out int slot);

        // 확인: 2일차 칸(1)이어야 한다.
        Assert.That(slot, Is.EqualTo(1));
    }

    [Test]
    public void 어제_1일차를_받았으면_오늘_칸_0_1일차은_Done이다()
    {
        // 준비: 어제 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedYesterday();

        // 실행: 오늘 기준 칸 0의 상태를 읽는다.
        AttendanceSlotState state = attendance.GetSlotState(0, Today);

        // 확인: Done이어야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Done));
    }

    [Test]
    public void 어제_1일차를_받았으면_오늘_칸_1_2일차은_Ready다()
    {
        // 준비: 어제 1일차를 받은 출석을 만든다.
        Attendance attendance = CreateClaimedYesterday();

        // 실행: 오늘 기준 칸 1의 상태를 읽는다.
        AttendanceSlotState state = attendance.GetSlotState(1, Today);

        // 확인: Ready여야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    [Test]
    public void TryClaim은_7_어제이면_오늘_받을_때_slot으로_0_1일차을_돌려준다()
    {
        // 준비: 받은 총 일수 7, 마지막 수령 날짜 어제로 출석을 복원한다.
        Attendance attendance = new Attendance(7, LastClaimDate.From(Yesterday));

        // 실행: 오늘 받고 받은 칸 번호를 얻는다.
        attendance.TryClaim(Today, out int slot);

        // 확인: 1일차 칸(0)이어야 한다.
        Assert.That(slot, Is.EqualTo(0));
    }

    [Test]
    public void GetSlotState는_7_어제이면_오늘_칸_0_1일차은_Ready다()
    {
        // 준비: 받은 총 일수 7, 마지막 수령 날짜 어제로 출석을 복원한다.
        Attendance attendance = new Attendance(7, LastClaimDate.From(Yesterday));

        // 실행: 오늘 기준 칸 0의 상태를 읽는다.
        AttendanceSlotState state = attendance.GetSlotState(0, Today);

        // 확인: Ready여야 한다.
        Assert.That(state, Is.EqualTo(AttendanceSlotState.Ready));
    }

    // 이슈 3 경계

    [Test]
    public void 복원_생성자는_0_없음으로_만들면_예외_없이_만들어지고_ClaimedCount는_0이다()
    {
        // 준비: 받은 총 일수 0, 마지막 수령 날짜 없음으로 출석을 복원한다.
        Attendance attendance = new Attendance(0, LastClaimDate.None);

        // 실행: 받은 총 일수를 읽는다.
        int claimedCount = attendance.ClaimedCount;

        // 확인: 0이어야 한다.
        Assert.That(claimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 어제_23시_59분_59초에_받았으면_오늘_0시_0분_0초에_true다()
    {
        // 준비: 어제 23:59:59에 받은 출석을 만든다.
        Attendance attendance = new Attendance();
        attendance.TryClaim(new DateTime(2026, 12, 7, 23, 59, 59), out _);

        // 실행: 오늘 00:00:00에 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 8, 0, 0, 0));

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 내일_0시_0분_0초에_받았으면_오늘_23시_59분_59초에_false다()
    {
        // 준비: 내일 00:00:00에 받은 출석을 만든다.
        Attendance attendance = new Attendance();
        attendance.TryClaim(new DateTime(2026, 12, 9, 0, 0, 0), out _);

        // 실행: 오늘 23:59:59에 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 8, 23, 59, 59));

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void TryClaim은_6_어제이면_오늘_받을_때_slot으로_6_7일차을_돌려준다()
    {
        // 준비: 받은 총 일수 6, 마지막 수령 날짜 어제로 출석을 복원한다.
        Attendance attendance = new Attendance(6, LastClaimDate.From(Yesterday));

        // 실행: 오늘 받고 받은 칸 번호를 얻는다.
        attendance.TryClaim(Today, out int slot);

        // 확인: 7일차 칸(6)이어야 한다.
        Assert.That(slot, Is.EqualTo(6));
    }

    [Test]
    public void GetSlotState는_6_어제에서_오늘_7일차를_받았으면_오늘_칸_0부터_6이_모두_Done이다()
    {
        // 준비: 받은 총 일수 6, 마지막 수령 날짜 어제로 출석을 복원하고 오늘 7일차를 받는다.
        Attendance attendance = new Attendance(6, LastClaimDate.From(Yesterday));
        attendance.TryClaim(Today, out _);

        // 실행: 오늘 기준 칸 0~6의 상태를 모은다.
        List<AttendanceSlotState> states = GetAllSlotStates(attendance);

        // 확인: 모두 Done이어야 한다.
        Assert.That(states, Has.All.EqualTo(AttendanceSlotState.Done));
    }

    [Test]
    public void GetSlotState는_14_오늘이면_오늘_칸_0부터_6이_모두_Done이다()
    {
        // 준비: 받은 총 일수 14, 마지막 수령 날짜 오늘로 출석을 복원한다.
        Attendance attendance = new Attendance(14, LastClaimDate.From(Today));

        // 실행: 오늘 기준 칸 0~6의 상태를 모은다.
        List<AttendanceSlotState> states = GetAllSlotStates(attendance);

        // 확인: 모두 Done이어야 한다.
        Assert.That(states, Has.All.EqualTo(AttendanceSlotState.Done));
    }

    [Test]
    public void GetSlotState는_0_오늘이면_오늘_칸_0부터_6이_모두_Wait다()
    {
        // 준비: 받은 총 일수 0, 마지막 수령 날짜 오늘로 출석을 복원한다.
        Attendance attendance = new Attendance(0, LastClaimDate.From(Today));

        // 실행: 오늘 기준 칸 0~6의 상태를 모은다.
        List<AttendanceSlotState> states = GetAllSlotStates(attendance);

        // 확인: 모두 Wait여야 한다.
        Assert.That(states, Has.All.EqualTo(AttendanceSlotState.Wait));
    }

    [Test]
    public void GetSlotState는_7_어제이면_오늘_칸_1부터_6_2부터_7일차은_모두_Wait다()
    {
        // 준비: 받은 총 일수 7, 마지막 수령 날짜 어제로 출석을 복원한다.
        Attendance attendance = new Attendance(7, LastClaimDate.From(Yesterday));

        // 실행: 오늘 기준 칸 1~6의 상태를 모은다.
        List<AttendanceSlotState> states = GetSecondToLastSlotStates(attendance);

        // 확인: 모두 Wait여야 한다.
        Assert.That(states, Has.All.EqualTo(AttendanceSlotState.Wait));
    }

    [Test]
    public void TryClaim은_7_어제이면_오늘_받은_뒤_ClaimedCount는_8이다()
    {
        // 준비: 받은 총 일수 7, 마지막 수령 날짜 어제로 출석을 복원한다.
        Attendance attendance = new Attendance(7, LastClaimDate.From(Yesterday));

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out _);

        // 확인: 받은 총 일수가 8이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(8));
    }

    // 이슈 3 예외

    [Test]
    public void 복원_생성자는_받은_총_일수가_마이너스_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행·확인: 받은 총 일수 -1로 복원하면 ArgumentOutOfRangeException을 던져야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1, LastClaimDate.None));
    }

    [Test]
    public void 내일_1일차를_받았으면_오늘_false다()
    {
        // 준비: 내일 1일차를 받은(시계를 되돌린) 출석을 만든다.
        Attendance attendance = CreateClaimedTomorrow();

        // 실행: 오늘 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 내일_1일차를_받았으면_오늘_받을_때_false를_돌려준다()
    {
        // 준비: 내일 1일차를 받은(시계를 되돌린) 출석을 만든다.
        Attendance attendance = CreateClaimedTomorrow();

        // 실행: 오늘 받는다.
        bool claimed = attendance.TryClaim(Today, out _);

        // 확인: 실패해야 한다.
        Assert.That(claimed, Is.False);
    }

    [Test]
    public void 내일_1일차를_받았으면_오늘_받아도_ClaimedCount는_1_그대로다()
    {
        // 준비: 내일 1일차를 받은(시계를 되돌린) 출석을 만든다.
        Attendance attendance = CreateClaimedTomorrow();

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out _);

        // 확인: 받은 총 일수는 1 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 복원_생성자로_1_어제를_만들고_어제_날짜를_넣으면_CanClaim은_false다()
    {
        // 준비: (1, 어제)로 복원한 출석을 만든다.
        Attendance attendance = new Attendance(1, LastClaimDate.From(Yesterday));

        // 실행: 어제 날짜로 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(Yesterday);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 복원_생성자로_1_어제를_만들고_오늘_날짜를_넣으면_CanClaim은_true다()
    {
        // 준비: (1, 어제)로 복원한 출석을 만든다.
        Attendance attendance = new Attendance(1, LastClaimDate.From(Yesterday));

        // 실행: 오늘 날짜로 받을 수 있는지 본다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 같은_엔티티에_어제_날짜로_false를_얻은_뒤_오늘_날짜를_넣으면_CanClaim은_true다()
    {
        // 준비: (1, 어제)로 복원한 출석을 만들고 어제 날짜로 먼저 묻는다.
        Attendance attendance = new Attendance(1, LastClaimDate.From(Yesterday));
        attendance.CanClaim(Yesterday);

        // 실행: 같은 엔티티에 오늘 날짜를 넣는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 같은_엔티티에_오늘_날짜로_true를_얻은_뒤_어제_날짜를_넣어도_CanClaim은_false다()
    {
        // 준비: (1, 어제)로 복원한 출석을 만들고 오늘 날짜로 먼저 묻는다.
        Attendance attendance = new Attendance(1, LastClaimDate.From(Yesterday));
        attendance.CanClaim(Today);

        // 실행: 같은 엔티티에 어제 날짜를 넣는다.
        bool canClaim = attendance.CanClaim(Yesterday);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 복원_1_어제는_어제_23시_59분_59초에_false이고_오늘_0시_0분_0초에_true다()
    {
        // 준비: (1, 어제)로 복원한 출석을 만든다.
        Attendance attendance = new Attendance(1, LastClaimDate.From(Yesterday));

        // 실행: 어제 23:59:59와 오늘 00:00:00로 각각 묻는다.
        bool beforeMidnight = attendance.CanClaim(new DateTime(2026, 12, 7, 23, 59, 59));
        bool afterMidnight = attendance.CanClaim(new DateTime(2026, 12, 8, 0, 0, 0));

        // 확인: 자정 전은 false, 자정 뒤는 true여야 한다.
        Assert.That(new[] { beforeMidnight, afterMidnight }, Is.EqualTo(new[] { false, true }));
    }

    [Test]
    public void 어제_날짜로_묻기만_해서는_ClaimedCount와_LastClaimDate가_바뀌지_않는다()
    {
        // 준비: (1, 어제)로 복원한 출석을 만든다.
        Attendance attendance = new Attendance(1, LastClaimDate.From(Yesterday));

        // 실행: 어제 날짜로 받을 수 있는지 묻는다.
        attendance.CanClaim(Yesterday);

        // 확인: 받은 총 일수는 1, 마지막 수령 날짜는 어제 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate.Date, Is.EqualTo(Yesterday));
    }

    // 이슈 6: 깨진 출석 데이터 복구

    [Test]
    public void Restore는_깨진_날짜이면_LastClaimDate의_Date가_오늘이다()
    {
        // 준비: 깨진 날짜를 정한다.
        LastClaimDate broken = LastClaimDate.Broken;

        // 실행: 오늘 날짜로 복원한다.
        Attendance attendance = Attendance.Restore(3, broken, Today, out _);

        // 확인: 마지막 수령 날짜가 오늘이어야 한다.
        Assert.That(attendance.LastClaimDate.Date, Is.EqualTo(Today));
    }

    [Test]
    public void Restore는_깨진_날짜이면_repaired가_true다()
    {
        // 실행: 깨진 날짜로 복원한다.
        Attendance.Restore(3, LastClaimDate.Broken, Today, out bool repaired);

        // 확인: 고쳤다고 알려야 한다.
        Assert.That(repaired, Is.True);
    }

    [Test]
    public void 깨진_날짜로_복원한_출석은_오늘_CanClaim이_false다()
    {
        // 준비: 깨진 날짜로 복원한다.
        Attendance attendance = Attendance.Restore(3, LastClaimDate.Broken, Today, out _);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void Restore는_정상_날짜이면_어제_그대로이고_repaired가_false다()
    {
        // 준비: 어제 날짜를 정한다.
        LastClaimDate yesterday = LastClaimDate.From(Yesterday);

        // 실행: 복원한다.
        Attendance attendance = Attendance.Restore(3, yesterday, Today, out bool repaired);

        // 확인: 날짜는 어제 그대로이고 고치지 않았어야 한다.
        Assert.That(attendance.LastClaimDate.Date, Is.EqualTo(Yesterday));
        Assert.That(repaired, Is.False);
    }

    [Test]
    public void Restore는_None이면_None_그대로이고_repaired가_false다()
    {
        // 실행: 날짜 없음으로 복원한다.
        Attendance attendance = Attendance.Restore(0, LastClaimDate.None, Today, out bool repaired);

        // 확인: None 그대로이고 고치지 않았어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(LastClaimDate.None));
        Assert.That(repaired, Is.False);
    }

    [Test]
    public void 깨진_날짜로_복원한_출석은_오늘_23시_59분_59초에_CanClaim이_false다()
    {
        // 준비: 깨진 날짜로 복원한다.
        Attendance attendance = Attendance.Restore(3, LastClaimDate.Broken, Today, out _);

        // 실행: 오늘 23:59:59로 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 8, 23, 59, 59));

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 깨진_날짜로_복원한_출석은_내일_0시_0분_0초에_CanClaim이_true다()
    {
        // 준비: 깨진 날짜로 복원한다.
        Attendance attendance = Attendance.Restore(3, LastClaimDate.Broken, Today, out _);

        // 실행: 내일 00:00:00으로 묻는다.
        bool canClaim = attendance.CanClaim(Tomorrow);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 깨진_날짜로_복원한_받은_총_일수_3은_내일_받으면_slot이_3이다()
    {
        // 준비: 받은 총 일수 3에 깨진 날짜로 복원한다.
        Attendance attendance = Attendance.Restore(3, LastClaimDate.Broken, Today, out _);

        // 실행: 내일 받는다.
        attendance.TryClaim(Tomorrow, out int slot);

        // 확인: 4일차(칸 3)여야 한다.
        Assert.That(slot, Is.EqualTo(3));
    }

    [Test]
    public void 깨진_날짜로_복원한_받은_총_일수_7은_내일_받으면_slot이_0이다()
    {
        // 준비: 받은 총 일수 7에 깨진 날짜로 복원한다.
        Attendance attendance = Attendance.Restore(7, LastClaimDate.Broken, Today, out _);

        // 실행: 내일 받는다.
        attendance.TryClaim(Tomorrow, out int slot);

        // 확인: 1일차(칸 0)여야 한다.
        Assert.That(slot, Is.EqualTo(0));
    }

    [Test]
    public void Restore는_오늘이_15시_30분이어도_고친_Date가_0시_0분_0초다()
    {
        // 준비: 시각이 낀 오늘을 정한다.
        DateTime now = new DateTime(2026, 12, 8, 15, 30, 0);

        // 실행: 깨진 날짜로 복원한다.
        Attendance attendance = Attendance.Restore(3, LastClaimDate.Broken, now, out _);

        // 확인: 시각이 버려진 00:00:00이어야 한다.
        Assert.That(attendance.LastClaimDate.Date, Is.EqualTo(new DateTime(2026, 12, 8)));
    }

    [Test]
    public void Restore는_받은_총_일수가_마이너스_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행·확인: 음수로 복원하면 ArgumentOutOfRangeException을 던져야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => Attendance.Restore(-1, LastClaimDate.Broken, Today, out _));
    }

    [Test]
    public void Broken을_직접_넣은_복원_생성자_출석은_오늘_CanClaim이_false다()
    {
        // 준비: 복원 생성자에 Broken을 직접 넣는다.
        Attendance attendance = new Attendance(3, LastClaimDate.Broken);

        // 실행: 오늘 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Today);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }
}

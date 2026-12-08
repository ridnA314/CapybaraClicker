using System;

// 받은 총 일수와 마지막 수령 날짜를 들고 수령 규칙을 맡는 출석 엔티티.
public class Attendance : IReadOnlyAttendance
{
    // 한 회차의 칸 수. 프리팹의 Slot1~Slot7과 맞춘 값이다.
    public const int SlotCount = 7;

    // 한 번도 받지 않은 출석(받은 총 일수 0, 마지막 수령 날짜 없음)을 만든다.
    public Attendance()
    {
        // 받은 총 일수를 0으로 둔다.
        ClaimedCount = 0;

        // 마지막 수령 날짜를 "없음"으로 둔다.
        LastClaimDate = LastClaimDate.None;
    }

    // 저장된 받은 총 일수와 마지막 수령 날짜로 출석을 복원한다. 받은 총 일수가 음수이면 ArgumentOutOfRangeException을 던진다.
    public Attendance(int claimedCount, LastClaimDate lastClaimDate)
    {
        // 받은 총 일수가 음수이면 예외를 던진다.
        if (claimedCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, "받은 총 일수는 0 이상이어야 한다.");
        }

        // 저장된 받은 총 일수를 둔다.
        ClaimedCount = claimedCount;

        // 저장된 마지막 수령 날짜를 둔다.
        LastClaimDate = lastClaimDate;
    }

    // 오늘 날짜로 출석을 복원한다. 마지막 수령 날짜가 "깨짐"이면 오늘로 고치고 repaired를 true로, 아니면 그대로 두고 false로 돌려준다.
    public static Attendance Restore(int claimedCount, LastClaimDate lastClaimDate, DateTime today, out bool repaired)
    {
        // 깨졌으면 오늘 날짜로 고치고 repaired를 true로 둔다.
        if (lastClaimDate.IsBroken)
        {
            repaired = true;
            return new Attendance(claimedCount, LastClaimDate.From(today));
        }

        // 아니면 그대로 복원하고 repaired를 false로 둔다.
        repaired = false;
        return new Attendance(claimedCount, lastClaimDate);
    }

    // 지금까지 받은 총 일수.
    public int ClaimedCount { get; private set; }

    // 마지막으로 받은 날짜.
    public LastClaimDate LastClaimDate { get; private set; }

    // 다음에 받을 칸 번호(0부터): ClaimedCount % SlotCount.
    public int NextSlot => ClaimedCount % SlotCount;

    // 오늘 날짜로 받을 수 있는지 본다. 날짜는 시각 없이 비교한다.
    public bool CanClaim(DateTime today)
    {
        // 마지막 수령 날짜가 깨졌으면 오늘 받은 것으로 보아 받을 수 없다.
        if (LastClaimDate.IsBroken)
        {
            return false;
        }

        // 한 번도 받지 않았으면 받을 수 있다.
        if (!LastClaimDate.HasValue)
        {
            return true;
        }

        // 오늘이 마지막 수령 날짜보다 뒤일 때만 받을 수 있다. 같은 날이거나 앞이면(시계를 되돌림) 받을 수 없다.
        return today.Date > LastClaimDate.Date;
    }

    // 오늘 날짜로 받는다. 성공하면 받은 칸 번호(0부터)를 slot에 담고 받은 총 일수를 1 늘리고 마지막 수령 날짜를 오늘로 둔다.
    public bool TryClaim(DateTime today, out int slot)
    {
        // 오늘 받을 수 없으면 칸 번호 -1과 함께 실패한다.
        if (!CanClaim(today))
        {
            slot = -1;
            return false;
        }

        // 받을 칸 번호를 담는다.
        slot = NextSlot;

        // 받은 총 일수를 1 늘리고 마지막 수령 날짜를 오늘로 둔다.
        ClaimedCount++;
        LastClaimDate = LastClaimDate.From(today);
        return true;
    }

    // 오늘 날짜 기준으로 칸(0부터)의 표시 상태를 돌려준다. 이번 회차에서 받은 칸은 Done, 오늘 받을 칸은 Ready, 나머지는 Wait.
    public AttendanceSlotState GetSlotState(int slot, DateTime today)
    {
        // 칸 번호가 범위 밖이면 예외를 던진다.
        if (slot < 0 || slot >= SlotCount)
        {
            throw new ArgumentOutOfRangeException(nameof(slot), slot, $"칸 번호는 0 이상 {SlotCount} 미만이어야 한다.");
        }

        // 오늘 7일차를 받은 직후(받은 총 일수가 0보다 크고 SlotCount의 배수, 마지막 수령 날짜가 오늘)면 모든 칸이 Done이다.
        if (ClaimedCount > 0 && NextSlot == 0 && LastClaimDate.Equals(LastClaimDate.From(today)))
        {
            return AttendanceSlotState.Done;
        }

        // 이번 회차에서 이미 받은 칸이면 Done이다.
        if (slot < NextSlot)
        {
            return AttendanceSlotState.Done;
        }

        // 다음에 받을 칸이고 오늘 받을 수 있으면 Ready다.
        if (slot == NextSlot && CanClaim(today))
        {
            return AttendanceSlotState.Ready;
        }

        // 나머지는 Wait다.
        return AttendanceSlotState.Wait;
    }
}

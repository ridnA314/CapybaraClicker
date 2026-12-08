using System;

// 출석을 읽기만 하는 약속. 상태를 바꾸는 TryClaim은 넣지 않는다.
public interface IReadOnlyAttendance
{
    // 지금까지 받은 총 일수.
    int ClaimedCount { get; }

    // 마지막으로 받은 날짜.
    LastClaimDate LastClaimDate { get; }

    // 다음에 받을 칸 번호(0부터): ClaimedCount % SlotCount.
    int NextSlot { get; }

    // 오늘 날짜로 받을 수 있는지 본다.
    bool CanClaim(DateTime today);

    // 오늘 날짜 기준으로 칸(0부터)의 표시 상태를 돌려준다.
    AttendanceSlotState GetSlotState(int slot, DateTime today);
}

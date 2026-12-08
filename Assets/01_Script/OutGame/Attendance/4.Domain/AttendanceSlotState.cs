// 출석 칸 하나의 표시 상태.
public enum AttendanceSlotState
{
    // 아직 차례가 아닌 칸
    Wait,
    // 오늘 받을 수 있는 칸
    Ready,
    // 이번 회차에서 이미 받은 칸
    Done
}

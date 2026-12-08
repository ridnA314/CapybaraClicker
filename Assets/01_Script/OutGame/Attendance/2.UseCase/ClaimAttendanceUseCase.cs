// 오늘의 출석 보상 받기(출석 기록 → 재화 지급)를 맡는 유스케이스 클래스.
public class ClaimAttendanceUseCase
{
    // 누르는 순간의 오늘 날짜로 받을 수 있는지 본다.
    public bool CanExecute()
    {
        // 출석 Manager에 오늘 받을 수 있는지 묻는다.
        return AttendanceManager.Instance.CanClaim();
    }

    // 받을 수 있으면 AttendanceManager.TryClaim으로 기록한 뒤 CurrencyManager.Add로 보상을 지급한다.
    public bool Execute()
    {
        // 받을 수 없으면 아무것도 바꾸지 않고 끝낸다.
        if (!CanExecute())
        {
            return false;
        }

        // 출석을 기록하고 받은 칸의 보상을 받는다. 실패하면 재화를 바꾸지 않는다.
        if (!AttendanceManager.Instance.TryClaim(out Currency reward))
        {
            return false;
        }

        // 기록한 보상을 재화에 더한다.
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}

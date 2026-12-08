using System;
using UnityEngine;

// 출석 보상 표와 출석 엔티티를 들고, 오늘 날짜로 수령을 기록하는 싱글톤 클래스.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 검사를 통과한 보상 표.
    private AttendanceRewardTable _rewards;

    // 지금 출석 상태. 상태를 바꾸는 곳은 이 Manager뿐이다.
    private Attendance _attendance;

    // 수령이 기록될 때마다 바뀐 뒤의 출석을 담아 한 번 호출되는 이벤트.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 오늘 날짜. DateTime.Now.Date를 읽는 유일한 곳이다.
    public DateTime Today => DateTime.Now.Date;

    // 지금 출석 상태를 읽기 전용으로 내어 준다.
    public IReadOnlyAttendance Current => _attendance;

    // 표를 검사해 보상 표를 만들고, 한 번도 받지 않은 출석 엔티티를 만든다.
    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        // 표가 연결되지 않았으면 시작할 수 없다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 표를 검사해 보상 표를 만든다. 잘못된 표면 생성자가 무엇이 잘못됐는지 적어 예외를 던진다.
        _rewards = new AttendanceRewardTable(_rewardTable.Rewards);

        // 한 번도 받지 않은 출석으로 시작한다. (저장된 상태 복원은 이슈 3에서 더한다)
        _attendance = new Attendance();
    }

    // 칸 번호(0부터)의 보상을 돌려준다.
    public Currency GetReward(int slot)
    {
        // 보상 표에서 그 칸의 보상을 읽어 돌려준다.
        return _rewards.GetReward(slot);
    }

    // 오늘 받을 수 있는지 본다.
    public bool CanClaim()
    {
        // 오늘 날짜로 엔티티에 묻는다.
        return _attendance.CanClaim(Today);
    }

    // 오늘 기준 칸(0부터)의 표시 상태를 돌려준다.
    public AttendanceSlotState GetSlotState(int slot)
    {
        // 오늘 날짜로 엔티티에 묻는다. 범위 밖 칸 번호의 예외는 그대로 올린다.
        return _attendance.GetSlotState(slot, Today);
    }

    // 오늘 날짜로 수령을 기록하고 받은 칸의 보상을 reward에 담는다. 성공하면 OnAttendanceChanged를 한 번 낸다.
    public bool TryClaim(out Currency reward)
    {
        // 오늘 받을 수 없으면 보상 없이 실패한다.
        if (!_attendance.TryClaim(Today, out int slot))
        {
            reward = default;
            return false;
        }

        // 받은 칸의 보상을 담는다.
        reward = _rewards.GetReward(slot);

        // 바뀐 뒤의 출석을 구독자에게 알린다.
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }
}

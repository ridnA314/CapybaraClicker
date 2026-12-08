using System;
using UnityEngine;

// 출석 보상 표를 들고 칸별 보상을 내어 주는 싱글톤 클래스. (이슈 2부터 출석 상태를 더한다)
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 검사를 통과한 보상 표.
    private AttendanceRewardTable _rewards;

    // 표가 연결됐는지 보고, 검사를 통과한 보상 표를 만든다.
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
    }

    // 칸 번호(0부터)의 보상을 돌려준다.
    public Currency GetReward(int slot)
    {
        // 보상 표에서 그 칸의 보상을 읽어 돌려준다.
        return _rewards.GetReward(slot);
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

// AttendanceRewardSpec 목록을 들고 있는 출석 보상 기획 값 표 ScriptableObject.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _rewards = new List<AttendanceRewardSpec>();

    public IReadOnlyList<AttendanceRewardSpec> Rewards => throw new NotImplementedException();
}

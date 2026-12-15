using UnityEngine;

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        ServerResponse response = await ServerApi.GetAsync("/tables/attendance_reward");

        AttendanceRewardTableDTO rewardTable = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);
        foreach (AttendanceRewardDTO reward in rewardTable.rewards)
        {
            Debug.Log($"day : {reward.day},  type : {reward.type}, amount : {reward.amount}");
        }
    }
}

using UnityEngine;
using UnityEngine.Networking;

public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        using UnityWebRequest request = UnityWebRequest.Get("http://localhost:8000/tables/attendance_reward");
        await request.SendWebRequest();

        string jsonText = request.downloadHandler.text;
        AttendanceRewardTableDTO rewardTable = JsonUtility.FromJson<AttendanceRewardTableDTO>(jsonText);
        foreach (AttendanceRewardDTO reward in rewardTable.rewards)
        {
            Debug.Log($"day : {reward.day},  type : {reward.type}, amount : {reward.amount}");
        }
    }
}

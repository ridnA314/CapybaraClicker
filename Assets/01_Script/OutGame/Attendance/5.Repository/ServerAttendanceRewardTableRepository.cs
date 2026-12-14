using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에서 출석 보상 표를 DTO로 받아 칸 번호 순서의 AttendanceRewardSpec 목록으로 바꿔 주는 저장소 클래스.
public class ServerAttendanceRewardTableRepository : IAttendanceRewardTableRepository
{
    // 보상 표를 받는 주소.
    private readonly string _url;

    // 응답을 기다리는 최대 초. 넘으면 받지 못한 것으로 본다.
    private readonly int _timeoutSeconds;

    public ServerAttendanceRewardTableRepository(string url, int timeoutSeconds)
    {
        // 주소와 대기 시간을 기억한다.
        _url = url;
        _timeoutSeconds = timeoutSeconds;
    }

    // 서버에서 표를 받아 칸 번호 순서의 목록으로 돌려준다. 받지 못했거나 깨졌으면 경고를 남기고 null을 돌려준다.
    public async Task<IReadOnlyList<AttendanceRewardSpec>> LoadRewardsAsync()
    {
        try
        {
            // 주소로 요청을 보내고 응답을 기다린다.
            using UnityWebRequest request = UnityWebRequest.Get(_url);
            request.timeout = _timeoutSeconds;
            await request.SendWebRequest();

            // 요청이 실패했으면 받지 못한 것이다.
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"출석 보상 표를 받지 못했습니다: {request.result}, {request.error}");
                return null;
            }

            // 응답 JSON을 DTO로 바꾼다.
            AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(request.downloadHandler.text);
            if (table == null || table.rewards == null)
            {
                Debug.LogWarning("출석 보상 표 응답에 rewards가 없습니다.");
                return null;
            }

            // 칸마다 일차(1부터)를 칸 번호(0부터)로 옮겨 담는다.
            AttendanceRewardSpec[] rewards = new AttendanceRewardSpec[table.rewards.Count];
            foreach (AttendanceRewardDTO reward in table.rewards)
            {
                // 칸이 비었거나 일차가 범위 밖이거나 겹치면 깨진 표다.
                int slot = reward != null ? reward.day - 1 : -1;
                if (slot < 0 || slot >= rewards.Length || rewards[slot] != null)
                {
                    Debug.LogWarning($"출석 보상 표의 일차가 잘못되었습니다: {(reward != null ? reward.day.ToString() : "null")}");
                    return null;
                }

                // 재화 종류 이름이 정의된 값이 아니면 깨진 표다.
                if (!Enum.TryParse(reward.type, true, out CurrencyType currencyType) || !Enum.IsDefined(typeof(CurrencyType), currencyType))
                {
                    Debug.LogWarning($"출석 보상 표의 재화 종류가 잘못되었습니다: {reward.day}일차 {reward.type}");
                    return null;
                }

                // 재화 종류와 수량으로 칸을 만든다.
                rewards[slot] = new AttendanceRewardSpec(currencyType, reward.amount);
            }

            // 다 옮긴 목록을 돌려준다.
            return rewards;
        }
        catch (Exception e)
        {
            // 잘못된 JSON 같은 예외도 받지 못한 것으로 본다.
            Debug.LogWarning($"출석 보상 표를 읽지 못했습니다: {e.Message}");
            return null;
        }
    }
}

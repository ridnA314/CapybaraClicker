using System;

// 서버가 보내는 출석 보상 한 칸의 JSON 모양. 필드 이름은 JSON 키와 같아야 한다.
[Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public int amount;
}

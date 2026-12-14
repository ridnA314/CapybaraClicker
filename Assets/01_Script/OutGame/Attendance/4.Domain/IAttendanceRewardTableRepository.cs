using System.Collections.Generic;
using System.Threading.Tasks;

// 출석 보상 표를 읽어 오는 약속. 어디서 어떻게 읽는지는 구현이 정한다.
// 받지 못했거나 데이터가 깨졌으면 예외 대신 null을 돌려준다.
public interface IAttendanceRewardTableRepository
{
    // 칸 번호(0부터) 순서대로 담은 보상 목록을 돌려준다. 받지 못했으면 null이다.
    Task<IReadOnlyList<AttendanceRewardSpec>> LoadRewardsAsync();
}

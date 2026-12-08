using System;
using System.Collections.Generic;

// 검사를 통과한 출석 보상 표. 만들 때 잘못된 표는 만들어지지 않게 막는다.
public sealed class AttendanceRewardTable
{
    // 표의 잘못된 곳을 모두 모아 돌려준다. 잘못된 곳이 없으면 빈 목록이다.
    public static IReadOnlyList<string> Validate(IReadOnlyList<AttendanceRewardSpec> rewards)
    {
        throw new NotImplementedException();
    }

    // 표를 검사하고, 잘못된 곳이 있으면 모두 적어 예외를 던진다.
    public AttendanceRewardTable(IReadOnlyList<AttendanceRewardSpec> rewards)
    {
        throw new NotImplementedException();
    }

    // 칸 번호(0부터 SlotCount - 1)의 보상을 Currency로 돌려준다.
    public Currency GetReward(int slot)
    {
        throw new NotImplementedException();
    }
}

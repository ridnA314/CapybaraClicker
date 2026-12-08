using System;
using System.Collections.Generic;

// 검사를 통과한 출석 보상 표. 만들 때 잘못된 표는 만들어지지 않게 막는다.
public sealed class AttendanceRewardTable
{
    // 칸 번호 순서대로 담은 보상.
    private readonly List<Currency> _rewards = new List<Currency>();

    // 표의 잘못된 곳을 모두 모아 돌려준다. 잘못된 곳이 없으면 빈 목록이다.
    public static IReadOnlyList<string> Validate(IReadOnlyList<AttendanceRewardSpec> rewards)
    {
        // 표가 비어 있으면 검사할 수 없다.
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards), "출석 보상 표가 비어 있습니다.");
        }

        // 잘못된 곳을 모을 목록을 만든다.
        List<string> errors = new List<string>();

        // 칸 수가 한 회차의 칸 수와 다르면 적는다.
        if (rewards.Count != Attendance.SlotCount)
        {
            errors.Add($"칸 수가 {Attendance.SlotCount}개가 아닙니다: {rewards.Count}개");
        }

        // 칸마다 잘못된 곳을 몇 일차인지와 함께 적는다.
        for (int i = 0; i < rewards.Count; i++)
        {
            // 칸 번호는 0부터라 1을 더해 일차로 적는다.
            AttendanceRewardSpec reward = rewards[i];
            int day = i + 1;

            // 칸이 비어 있으면 나머지는 볼 수 없으니 다음 칸으로 넘어간다.
            if (reward == null)
            {
                errors.Add($"{day}일차 칸이 비어 있습니다.");
                continue;
            }

            // 재화 종류가 enum에 정의된 값(Count 제외)이 아니면 적는다.
            if (reward.CurrencyType < 0 || reward.CurrencyType >= CurrencyType.Count)
            {
                errors.Add($"{day}일차 재화 종류가 정의되지 않았습니다: {reward.CurrencyType}");
            }

            // 수량이 0 이하이거나 NaN·무한대이면 적는다.
            if (double.IsNaN(reward.Amount) || double.IsInfinity(reward.Amount) || reward.Amount <= 0)
            {
                errors.Add($"{day}일차 수량은 0보다 큰 유한한 수여야 합니다: {reward.Amount}");
            }
        }

        // 모은 목록을 돌려준다.
        return errors;
    }

    // 표를 검사하고, 잘못된 곳이 있으면 모두 적어 예외를 던진다.
    public AttendanceRewardTable(IReadOnlyList<AttendanceRewardSpec> rewards)
    {
        // 표를 검사해 잘못된 곳이 있으면 모두 적어 예외를 던진다. 표가 null이면 Validate가 ArgumentNullException을 던진다.
        IReadOnlyList<string> errors = Validate(rewards);
        if (errors.Count > 0)
        {
            throw new ArgumentException($"출석 보상 표가 잘못되었습니다.\n{string.Join("\n", errors)}", nameof(rewards));
        }

        // 칸마다 재화 종류와 수량으로 보상을 만들어 순서대로 넣는다.
        foreach (AttendanceRewardSpec reward in rewards)
        {
            _rewards.Add(new Currency(reward.CurrencyType, reward.Amount));
        }
    }

    // 칸 번호(0부터 SlotCount - 1)의 보상을 Currency로 돌려준다.
    public Currency GetReward(int slot)
    {
        // 그 칸의 보상을 돌려준다.
        return _rewards[slot];
    }
}

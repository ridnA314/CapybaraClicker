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

        // 칸마다 비어 있거나, 재화 종류가 정의되지 않았거나, 수량이 0 이하·NaN·무한대이면 몇 일차인지 적는다.
        for (int i = 0; i < rewards.Count; i++)
        {
            if (rewards[i] == null)
            {
                errors.Add($"{i + 1}일차 칸이 비어 있습니다.");
                continue;
            }

            if (rewards[i].CurrencyType < 0 || rewards[i].CurrencyType >= CurrencyType.Count)
            {
                errors.Add($"{i + 1}일차 재화 종류가 정의되지 않았습니다: {rewards[i].CurrencyType}");
            }

            if (double.IsNaN(rewards[i].Amount) || double.IsInfinity(rewards[i].Amount) || rewards[i].Amount <= 0)
            {
                errors.Add($"{i + 1}일차 수량은 0보다 큰 유한한 수여야 합니다: {rewards[i].Amount}");
            }
        }

        // 모은 목록을 돌려준다.
        return errors;
    }

    // 표를 검사하고, 잘못된 곳이 있으면 모두 적어 예외를 던진다.
    public AttendanceRewardTable(IReadOnlyList<AttendanceRewardSpec> rewards)
    {
        // 표가 비어 있으면 만들 수 없다.
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards), "출석 보상 표가 비어 있습니다.");
        }

        // 표를 검사해 잘못된 곳이 있으면 모두 적어 예외를 던진다.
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

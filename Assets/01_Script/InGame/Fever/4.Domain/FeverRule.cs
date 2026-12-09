using System;
using System.Collections.Generic;

// 피버 규칙 값 세 개를 든 값 객체. 값이 잘못되면 만들 때 예외를 던진다.
public readonly struct FeverRule
{
    // 세 값을 검사한 뒤 그대로 든다.
    public FeverRule(int clicksToFever, float duration, double damageMultiplier)
    {
        // 잘못된 항목이 있으면 메시지를 모두 이어 붙여 예외 하나로 던진다.
        IReadOnlyList<string> errors = Validate(clicksToFever, duration, damageMultiplier);
        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join(" ", errors));
        }

        // 받은 값을 그대로 저장한다.
        ClicksToFever = clicksToFever;
        Duration = duration;
        DamageMultiplier = damageMultiplier;
    }

    // 0 이하인 항목(ClicksToFever, Duration, DamageMultiplier)마다 메시지 하나씩 담아 돌려준다. 문제가 없으면 빈 목록이다.
    public static IReadOnlyList<string> Validate(int clicksToFever, float duration, double damageMultiplier)
    {
        // 항목마다 0 이하인지 보고 메시지를 모은다.
        List<string> errors = new List<string>();
        if (clicksToFever <= 0)
        {
            errors.Add($"ClicksToFever는 0보다 커야 한다: {clicksToFever}");
        }

        if (duration <= 0)
        {
            errors.Add($"Duration은 0보다 커야 한다: {duration}");
        }

        if (damageMultiplier <= 0)
        {
            errors.Add($"DamageMultiplier는 0보다 커야 한다: {damageMultiplier}");
        }

        return errors;
    }

    // 피버까지 필요한 수동 클릭 수.
    public int ClicksToFever { get; }

    // 피버 지속 시간(초).
    public float Duration { get; }

    // 피버 중 대미지 배율.
    public double DamageMultiplier { get; }
}

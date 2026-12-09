using System;

// 쌓인 클릭 수를 들고 있는 피버 엔티티.
public class Fever : IReadOnlyFever
{
    // 게이지 퍼센트의 최댓값.
    private const int MaxPercent = 100;

    // 충전 중 대미지 배율(배율 없음).
    private const double NormalMultiplier = 1d;

    private readonly FeverRule _rule;

    // 규칙을 받아 클릭 수 0인 상태로 만든다.
    public Fever(FeverRule rule)
    {
        // 규칙을 저장한다. 클릭 수는 기본값 0이다.
        _rule = rule;
    }

    // 피버 남은 시간(초). 충전 중에는 0.
    public float RemainingTime { get; private set; }

    // 피버 중인가 (RemainingTime > 0).
    public bool IsActive => RemainingTime > 0f;

    // 쌓인 수동 클릭 수.
    public int ClickCount { get; private set; }

    // 충전 중이면 클릭 수 / ClicksToFever, 피버 중이면 RemainingTime / Duration.
    public float GaugeRatio => IsActive ? RemainingTime / _rule.Duration : (float)ClickCount / _rule.ClicksToFever;

    // 충전 중이면 ToPercent(ClickCount, ClicksToFever), 피버 중이면 ToPercent(RemainingTime, Duration).
    public int GaugePercent => IsActive
        ? ToPercent(RemainingTime, _rule.Duration)
        : ToPercent(ClickCount, _rule.ClicksToFever);

    // 지금 대미지 배율. 충전 중 1, 피버 중 규칙의 DamageMultiplier.
    public double DamageMultiplier => IsActive ? _rule.DamageMultiplier : NormalMultiplier;

    // 피버 중이면 false, 충전 중이면 클릭 수를 1 늘리고 30번째에 피버를 시작한 뒤 true를 돌려준다.
    public bool AddClick()
    {
        // 피버 중이면 아무것도 바꾸지 않고 false를 돌려준다.
        if (IsActive)
        {
            return false;
        }

        // 클릭 수를 1 늘린다.
        ClickCount++;

        // 클릭 수가 필요 수에 닿으면 클릭 수를 비우고 피버를 시작한다.
        if (ClickCount >= _rule.ClicksToFever)
        {
            ClickCount = 0;
            RemainingTime = _rule.Duration;
        }

        // 충전 중이었으므로 true를 돌려준다.
        return true;
    }

    // 지난 시간만큼 피버 남은 시간을 줄인다. 0 이하가 되면 RemainingTime 0, ClickCount 0인 충전 중으로 바꾼다. 넘친 시간은 버린다. 바뀌었으면 true.
    public bool Tick(float deltaTime)
    {
        // 시간이 흐르지 않았거나(0 이하, NaN) 충전 중이면 아무것도 바꾸지 않고 false를 돌려준다.
        if (!(deltaTime > 0f) || !IsActive)
        {
            return false;
        }

        // 지난 시간만큼 남은 시간을 줄인다.
        RemainingTime -= deltaTime;

        // 0 이하가 되면 넘친 시간은 버리고 클릭 수 0인 충전 중으로 바꾼다.
        if (RemainingTime <= 0f)
        {
            RemainingTime = 0f;
            ClickCount = 0;
        }

        // 남은 시간이 바뀌었으므로 true를 돌려준다.
        return true;
    }

    // value × 100 / max를 정수 나눗셈으로 계산하고 0~100으로 자른다.
    public static int ToPercent(int value, int max)
    {
        // long으로 계산해 곱셈 오버플로를 막고, 정수 나눗셈 결과를 0~100으로 자른다.
        long percent = (long)value * MaxPercent / max;
        return (int)Math.Clamp(percent, 0L, MaxPercent);
    }

    // value × 100 / max를 정수로 버리고 0~100으로 자른다.
    public static int ToPercent(float value, float max)
    {
        // 정수로 버린 백분율을 0~100으로 자른다.
        int percent = (int)(value * MaxPercent / max);
        return Math.Clamp(percent, 0, MaxPercent);
    }
}

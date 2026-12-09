using System;

// 쌓인 클릭 수를 들고 있는 피버 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverRule _rule;

    // 규칙을 받아 클릭 수 0인 상태로 만든다.
    public Fever(FeverRule rule)
    {
        // 규칙을 저장한다. 클릭 수는 기본값 0이다.
        _rule = rule;
    }

    // 쌓인 수동 클릭 수.
    public int ClickCount { get; private set; }

    // 클릭 수 / ClicksToFever.
    public float GaugeRatio => (float)ClickCount / _rule.ClicksToFever;

    // ToPercent(ClickCount, ClicksToFever).
    public int GaugePercent => ToPercent(ClickCount, _rule.ClicksToFever);

    // 클릭 수를 1 늘리고 true를 돌려준다. (30번째 클릭의 처리는 이슈 2)
    public bool AddClick()
    {
        // 클릭 수를 1 늘리고 true를 돌려준다.
        ClickCount++;
        return true;
    }

    // value × 100 / max를 정수 나눗셈으로 계산하고 0~100으로 자른다.
    public static int ToPercent(int value, int max)
    {
        // long으로 계산해 곱셈 오버플로를 막고, 정수 나눗셈 결과를 0~100으로 자른다.
        long percent = (long)value * 100 / max;
        return (int)Math.Clamp(percent, 0L, 100L);
    }
}

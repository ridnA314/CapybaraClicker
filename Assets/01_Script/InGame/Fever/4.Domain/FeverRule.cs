// 피버 규칙 값 세 개를 든 값 객체. 값 검사는 이슈 5에서 더한다.
public readonly struct FeverRule
{
    // 세 값을 그대로 든다. 이 이슈에서는 검사하지 않는다.
    public FeverRule(int clicksToFever, float duration, double damageMultiplier)
    {
        // 받은 값을 그대로 저장한다.
        ClicksToFever = clicksToFever;
        Duration = duration;
        DamageMultiplier = damageMultiplier;
    }

    // 피버까지 필요한 수동 클릭 수.
    public int ClicksToFever { get; }

    // 피버 지속 시간(초).
    public float Duration { get; }

    // 피버 중 대미지 배율.
    public double DamageMultiplier { get; }
}

// 피버 상태를 읽기만 하는 약속. 상태를 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyFever
{
    // 쌓인 수동 클릭 수.
    int ClickCount { get; }

    // 게이지 비율(0~1).
    float GaugeRatio { get; }

    // 게이지 정수 퍼센트(0~100).
    int GaugePercent { get; }

    // 피버 남은 시간(초). 충전 중에는 0.
    float RemainingTime { get; }

    // 피버 중인가 (RemainingTime > 0).
    bool IsActive { get; }

    // 지금 대미지 배율. 충전 중 1, 피버 중 규칙의 DamageMultiplier.
    double DamageMultiplier { get; }
}

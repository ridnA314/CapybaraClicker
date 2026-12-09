using System;

// 룰렛을 읽기만 하는 약속. 상태를 바꾸는 TrySpin은 넣지 않는다.
public interface IReadOnlyRoulette
{
    // 하루에 돌릴 수 있는 최대 횟수.
    int DailyMax { get; }

    // 마지막으로 돌린 날 쓴 횟수.
    int UsedCount { get; }

    // 마지막으로 돌린 날짜.
    LastSpinDate LastSpinDate { get; }

    // 오늘 날짜 기준 남은 횟수.
    int GetRemaining(DateTime today);

    // 오늘 날짜로 돌릴 수 있는지 본다.
    bool CanSpin(DateTime today);
}

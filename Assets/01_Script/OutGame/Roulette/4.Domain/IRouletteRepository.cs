using System;

// 룰렛의 쓴 횟수와 마지막 날짜를 따로 읽고 쓰는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
// 불러올 때 값이 없으면 기본값(0, 없음)을, 읽을 수 없으면 "깨짐"을 돌려주고 예외는 던지지 않는다.
public interface IRouletteRepository
{
    // 저장된 쓴 횟수를 돌려준다. 값이 없으면 0, 읽을 수 없거나 음수이면 broken을 true로 두고 0을 돌려준다.
    int LoadUsedCount(out bool broken);

    // 저장된 마지막 날짜를 돌려준다. 값이 없으면 LastSpinDate.None, 읽을 수 없으면 LastSpinDate.Broken이다.
    LastSpinDate LoadLastSpinDate();

    // 쓴 횟수를 저장한다.
    void SaveUsedCount(int usedCount);

    // 마지막 날짜(시각은 버림)를 저장한다.
    void SaveLastSpinDate(DateTime date);
}

using System;

// 받은 총 일수와 마지막 수령 날짜를 읽고 쓰는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
// 불러올 때 값이 없으면 예외 대신 기본값(0, 없음)을 돌려준다. (깨진 값의 처리는 이슈 6에서 더한다)
public interface IAttendanceRepository
{
    // 저장된 받은 총 일수를 돌려준다. 저장된 값이 없으면 0이다.
    int LoadClaimedCount();

    // 저장된 마지막 수령 날짜를 돌려준다. 저장된 값이 없으면 LastClaimDate.None이다.
    LastClaimDate LoadLastClaimDate();

    // 받은 총 일수를 저장한다.
    void SaveClaimedCount(int claimedCount);

    // 마지막 수령 날짜(시각은 버림)를 저장한다.
    void SaveLastClaimDate(DateTime date);
}

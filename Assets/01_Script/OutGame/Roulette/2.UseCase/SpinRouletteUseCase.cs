// 룰렛 돌리기(횟수 기록 → 젬 지급)를 맡는 유스케이스 클래스.
public class SpinRouletteUseCase
{
    // 누르는 순간의 오늘 날짜로 돌릴 수 있는지 본다.
    public bool CanExecute()
    {
        // 룰렛 Manager에 오늘 돌릴 수 있는지 묻는다.
        return RouletteManager.Instance.CanSpin();
    }

    // 돌릴 수 있으면 RouletteManager.TrySpin으로 기록한 뒤 CurrencyManager.Add로 보상을 지급한다.
    public bool Execute()
    {
        // 돌릴 수 없으면 아무것도 바꾸지 않고 끝낸다.
        if (!CanExecute())
        {
            return false;
        }

        // 칸을 뽑고 횟수를 기록한다. 실패하면 재화를 바꾸지 않는다.
        if (!RouletteManager.Instance.TrySpin(out RouletteSpinResult result))
        {
            return false;
        }

        // 뽑힌 칸의 보상을 재화에 더한다.
        CurrencyManager.Instance.Add(result.Reward);
        return true;
    }
}

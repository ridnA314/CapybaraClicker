// 업그레이드 레벨을 읽고 쓰는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IUpgradeRepository
{
    // 업그레이드 종류의 저장된 레벨을 돌려준다. 저장된 값이 없거나 음수면 0이다.
    int LoadLevel(UpgradeType type);

    // 업그레이드 종류의 레벨을 저장한다.
    void SaveLevel(UpgradeType type, int level);
}

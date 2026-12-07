using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 정수로 저장하고 읽는 일반 클래스.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public int LoadLevel(UpgradeType type)
    {
        // 업그레이드 종류의 키를 만든다.
        string key = GetKey(type);

        // 저장된 값이 없으면 레벨 0을 돌려준다.
        if (!PlayerPrefs.HasKey(key))
        {
            return 0;
        }

        // 저장된 레벨을 읽고, 음수면 0을 돌려준다.
        int level = PlayerPrefs.GetInt(key, 0);
        return level < 0 ? 0 : level;
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 업그레이드 종류의 키를 만든다.
        string key = GetKey(type);

        // 레벨을 정수로 저장한다.
        PlayerPrefs.SetInt(key, level);

        // 디스크에 바로 기록한다.
        PlayerPrefs.Save();
    }

    // 업그레이드 종류마다 다른 PlayerPrefs 키를 만드는 유일한 곳.
    private static string GetKey(UpgradeType type)
    {
        return KeyPrefix + type;
    }
}

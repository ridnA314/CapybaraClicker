using System;
using UnityEngine;

// 업그레이드 레벨을 계정의 이메일별로 PlayerPrefs에 정수로 저장하고 읽는 일반 클래스.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    // 모든 키 앞에 붙여 계정마다 저장 칸을 나누는 이메일.
    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 비어 있으면 계정을 구별할 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public int LoadLevel(UpgradeType type)
    {
        Debug.Log($"LoadLevel({type})");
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

    // 계정과 업그레이드 종류마다 다른 PlayerPrefs 키({이메일}_Upgrade_{종류})를 만드는 유일한 곳.
    private string GetKey(UpgradeType type)
    {
        return $"{_email}_{KeyPrefix}{type}";
    }
}

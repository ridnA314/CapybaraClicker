using System;
using System.Globalization;
using UnityEngine;

// 룰렛의 쓴 횟수와 마지막 날짜를 계정의 이메일별로 PlayerPrefs에 저장하고 읽는 일반 클래스.
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    // 쓴 횟수 키의 뒷부분. 키는 {이메일}_Roulette_UsedCount다.
    private const string UsedCountKeySuffix = "Roulette_UsedCount";

    // 마지막 날짜 키의 뒷부분. 키는 {이메일}_Roulette_LastSpinDate다.
    private const string LastSpinDateKeySuffix = "Roulette_LastSpinDate";

    // 마지막 날짜를 적는 형식. InvariantCulture로 읽고 쓴다.
    private const string DateFormat = "yyyy-MM-dd";

    // 정수로 읽히지 않을 때 GetInt가 돌려줄 값. 음수라 깨짐으로 본다.
    private const int UnreadableUsedCount = -1;

    // 모든 키 앞에 붙여 계정마다 저장 칸을 나누는 이메일.
    private readonly string _email;

    // 이메일로 저장소를 만든다. 이메일이 비어 있으면 ArgumentException을 던진다.
    public PlayerPrefsRouletteRepository(string email)
    {
        // 이메일이 비어 있으면 계정을 구별할 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        // 모든 키 앞에 붙일 이메일을 둔다.
        _email = email;
    }

    // 키가 없으면 0, 정수로 읽히지 않거나 음수이면 깨짐(broken = true, 0), 아니면 저장된 정수를 돌려준다.
    public int LoadUsedCount(out bool broken)
    {
        // 쓴 횟수의 키를 만든다.
        string key = GetKey(UsedCountKeySuffix);

        // 저장된 값이 없으면 0을 돌려준다.
        if (!PlayerPrefs.HasKey(key))
        {
            broken = false;
            return 0;
        }

        // 정수로 읽히지 않으면 GetInt가 -1을 준다. 음수이면 깨짐으로 돌려준다.
        int usedCount = PlayerPrefs.GetInt(key, UnreadableUsedCount);
        if (usedCount < 0)
        {
            broken = true;
            return 0;
        }

        // 읽은 쓴 횟수를 돌려준다.
        broken = false;
        return usedCount;
    }

    // 키가 없으면 None, yyyy-MM-dd로 읽히지 않으면 Broken, 아니면 읽은 날짜를 돌려준다.
    public LastSpinDate LoadLastSpinDate()
    {
        // 마지막 날짜의 키를 만든다.
        string key = GetKey(LastSpinDateKeySuffix);

        // 저장된 값이 없으면 없음을 돌려준다.
        if (!PlayerPrefs.HasKey(key))
        {
            return LastSpinDate.None;
        }

        // yyyy-MM-dd로 읽히지 않으면 예외 대신 깨짐을 돌려준다.
        string saved = PlayerPrefs.GetString(key, string.Empty);
        if (!DateTime.TryParseExact(saved, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            return LastSpinDate.Broken;
        }

        // 읽은 날짜로 마지막 날짜를 만든다.
        return LastSpinDate.From(date);
    }

    // 쓴 횟수를 정수로 저장하고 바로 PlayerPrefs.Save()를 부른다.
    public void SaveUsedCount(int usedCount)
    {
        // 쓴 횟수를 정수로 저장한다.
        PlayerPrefs.SetInt(GetKey(UsedCountKeySuffix), usedCount);

        // 디스크에 바로 기록한다.
        PlayerPrefs.Save();
    }

    // 날짜를 yyyy-MM-dd(InvariantCulture)로 저장하고 바로 PlayerPrefs.Save()를 부른다.
    public void SaveLastSpinDate(DateTime date)
    {
        // 시각을 버린 날짜를 문화권과 무관한 yyyy-MM-dd 문자열로 저장한다.
        PlayerPrefs.SetString(GetKey(LastSpinDateKeySuffix), date.Date.ToString(DateFormat, CultureInfo.InvariantCulture));

        // 디스크에 바로 기록한다.
        PlayerPrefs.Save();
    }

    // 계정과 항목마다 다른 PlayerPrefs 키({이메일}_{뒷부분})를 만드는 유일한 곳.
    private string GetKey(string keySuffix)
    {
        return $"{_email}_{keySuffix}";
    }
}

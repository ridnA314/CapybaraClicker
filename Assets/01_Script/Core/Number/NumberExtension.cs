using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 단위를 붙여 줄여 적는 확장 메서드 모음
public static class NumberExtension
{
    private static readonly string[] Units = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 음수면 부호를 떼어 두고 크기만 다룬다
        string sign = value < 0 ? "-" : "";
        double scaled = Math.Abs(value);

        // 1000 이상이면 1000으로 나누며 단위를 올린다
        int unitIndex = 0;
        while (scaled >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
        }

        // 소수 자릿수를 정해 반올림한다
        int decimals = GetDecimals(scaled, unitIndex);
        double rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);

        // 반올림해서 1000이 되면 다음 단위로 올린다
        if (rounded >= 1000 && unitIndex < Units.Length - 1)
        {
            scaled /= 1000;
            unitIndex++;
            decimals = GetDecimals(scaled, unitIndex);
            rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        }

        // 반올림으로 10이나 100에 닿았으면 자릿수를 다시 정한다
        int roundedDecimals = GetDecimals(rounded, unitIndex);
        if (roundedDecimals != decimals)
        {
            decimals = roundedDecimals;
            rounded = Math.Round(scaled, decimals, MidpointRounding.AwayFromZero);
        }

        // 소수점은 기기 언어와 관계없이 마침표로 적는다
        return sign + rounded.ToString("F" + decimals, CultureInfo.InvariantCulture) + Units[unitIndex];
    }

    // 단위가 없으면 소수 없이, 있으면 크기에 따라 0~2자리를 쓴다
    private static int GetDecimals(double scaled, int unitIndex)
    {
        if (unitIndex == 0) return 0;
        if (scaled >= 100) return 0;
        if (scaled >= 10) return 1;
        return 2;
    }
}

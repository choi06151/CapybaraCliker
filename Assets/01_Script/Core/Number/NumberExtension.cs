using System;
using System.Globalization;

// 큰 숫자를 1.50K, 2.30M처럼 줄여 적는 확장 메서드 모음
public static class NumberExtension
{
    // 1000배마다 붙는 단위 (0번은 단위 없음)
    private static readonly string[] Units = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 숫자가 아니거나 무한대면 그대로 적는다
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        bool isNegative = value < 0;
        double scaled = Math.Abs(value);
        int tier = 0;

        // 1000 이상이면 1000으로 나누며 단위를 올린다
        while (scaled >= 1000 && tier < Units.Length - 1)
        {
            scaled /= 1000;
            tier++;
        }

        // 자릿수 규칙대로 반올림한다
        double rounded = Round(scaled, tier);

        // 반올림해서 1000이 되면 다음 단위로 올리고 다시 반올림한다
        if (rounded >= 1000 && tier < Units.Length - 1)
        {
            tier++;
            rounded = Round(rounded / 1000, tier);
        }

        // 반올림 결과 기준으로 소수 자릿수를 다시 정한다 (99.96 → 100, 9.999 → 10.0)
        int decimals = GetDecimals(rounded, tier);
        string number = rounded.ToString("F" + decimals, CultureInfo.InvariantCulture);

        // 0으로 반올림되면 부호를 붙이지 않는다
        string sign = isNegative && rounded != 0 ? "-" : "";
        return sign + number + Units[tier];
    }

    private static double Round(double scaled, int tier)
    {
        return Math.Round(scaled, GetDecimals(scaled, tier), MidpointRounding.AwayFromZero);
    }

    // 단위가 없으면 소수 0자리, 100 이상이면 0자리, 10 이상이면 1자리, 그 아래면 2자리
    private static int GetDecimals(double scaled, int tier)
    {
        if (tier == 0 || scaled >= 100)
        {
            return 0;
        }

        return scaled >= 10 ? 1 : 2;
    }
}

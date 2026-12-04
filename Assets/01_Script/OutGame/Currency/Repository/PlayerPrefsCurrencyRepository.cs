using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 저장하고 불러오는 클래스
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(Currency currency)
    {
        // double은 PlayerPrefs에 직접 못 넣으므로 문화권과 무관한 문자열로 저장한다
        PlayerPrefs.SetString(GetKey(currency.Type), currency.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 앱이 갑자기 꺼져도 잃지 않도록 바로 디스크에 쓴다
        PlayerPrefs.Save();
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 문자열이 없으면 0으로 시작한다
        string saved = PlayerPrefs.GetString(GetKey(type), "0");

        // 숫자가 아니거나 Currency가 허용하지 않는 값(음수, 무한대)이면 0으로 되돌린다
        if (!double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
            || double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            amount = 0;
        }

        return new Currency(type, amount);
    }

    private static string GetKey(CurrencyType type)
    {
        // 재화 종류마다 다른 키를 만든다
        return KeyPrefix + type;
    }
}

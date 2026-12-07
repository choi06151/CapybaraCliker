using System.Globalization;
using UnityEngine;

// 재화 잔액을 계정(이메일)마다 따로 PlayerPrefs에 저장하고 불러오는 클래스
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    private readonly string _email;

    public PlayerPrefsCurrencyRepository(string email)
    {
        // 이메일이 없으면 계정을 구별할 수 없으므로 만들 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new System.ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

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

    private string GetKey(CurrencyType type)
    {
        // 이메일과 재화 종류마다 다른 키를 만든다 (예: a@b.com_Currency_Gold)
        return _email + "_" + KeyPrefix + type;
    }
}

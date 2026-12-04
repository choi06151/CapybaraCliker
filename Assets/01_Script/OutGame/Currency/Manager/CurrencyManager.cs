using System;

// 골드와 젬의 잔액을 들고 있고, 잔액이 바뀌면 이벤트로 알리는 클래스
public class CurrencyManager : SingletonBehavior<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    // 재화가 바뀔 때 알린다
    public event Action OnCurrencyChanged;

    public double Get(CurrencyType type)
    {
        return _balances[(int)type];
    }

    public void Add(CurrencyType type, double amount)
    {
        // 0 이하는 무시한다
        if (amount <= 0)
        {
            return;
        }

        // 잔액을 늘리고 알린다
        _balances[(int)type] += amount;
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        // 0 이하는 거절한다
        if (amount <= 0)
        {
            return false;
        }

        // 잔액이 모자라면 거절한다
        if (_balances[(int)type] < amount)
        {
            return false;
        }

        // 잔액을 줄이고 알린다
        _balances[(int)type] -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }
}

using System;

// 골드와 젬의 잔액을 들고 있고, 잔액이 바뀌면 저장하고 이벤트로 알리는 클래스
public class CurrencyManager : SingletonBehavior<CurrencyManager>
{
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    private ICurrencyRepository _repository;

    // 재화가 바뀔 때 알린다
    public event Action OnCurrencyChanged;

    protected override void Awake()
    {
        // 중복 인스턴스면 싱글턴이 스스로 지우므로 먼저 처리한다
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 통합 저장소를 받는다
        _repository = PlayerDataManager.Instance.CurrencyRepository;

        // 저장된 잔액을 모두 불러온다 (배열 기본값은 종류가 Gold로 고정되므로 전부 채운다)
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public Currency Get(CurrencyType type)
    {
        return _balances[(int)type];
    }

    public void Add(Currency amount)
    {
        // 0이면 바뀐 게 없으므로 무시한다
        if (amount.IsZero)
        {
            return;
        }

        // 잔액을 늘리고 저장한 뒤 알린다
        Currency balance = _balances[(int)amount.Type] + amount;
        Apply(balance);
    }

    public bool TrySpend(Currency cost)
    {
        // 0이면 쓸 것이 없으므로 거절한다
        if (cost.IsZero)
        {
            return false;
        }

        // 잔액이 모자라면 거절한다
        Currency balance = _balances[(int)cost.Type];
        if (balance < cost)
        {
            return false;
        }

        // 잔액을 줄이고 저장한 뒤 알린다
        Apply(balance - cost);
        return true;
    }

    private void Apply(Currency balance)
    {
        // 새 잔액을 담고 저장한 뒤 알린다
        _balances[(int)balance.Type] = balance;
        _repository.Save(balance);
        OnCurrencyChanged?.Invoke();
    }
}

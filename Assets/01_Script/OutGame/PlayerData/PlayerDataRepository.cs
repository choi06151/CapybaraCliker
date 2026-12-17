using System.Collections.Generic;

// 재화 잔액과 업그레이드 레벨을 한 PlayerData에 모아 저장하고 불러오는 저장소
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 들고 있는 플레이어 데이터
    private readonly PlayerData _data = new PlayerData();

    public void Save(Currency currency)
    {
        // 재화 종류별 잔액을 담는다
        _data.currencies[currency.Type] = currency.Amount;
    }

    public Currency Load(CurrencyType type)
    {
        // 담긴 잔액을 꺼낸다 (없으면 0)
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Upgrade upgrade)
    {
        // 업그레이드 종류별 레벨을 담는다
        _data.upgrades[upgrade.Type] = upgrade.Level;
    }

    public int LoadLevel(UpgradeType type)
    {
        // 담긴 레벨을 꺼낸다 (없으면 0)
        return _data.upgrades.GetValueOrDefault(type);
    }
}

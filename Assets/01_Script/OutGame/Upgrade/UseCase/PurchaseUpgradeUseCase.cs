// 업그레이드를 살 수 있는지 확인하고, 비용을 내고 레벨을 올리는 유스케이스
public class PurchaseUpgradeUseCase
{
    public bool CanExecute(UpgradeType type)
    {
        // 최대 레벨이면 살 수 없다
        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(type);
        if (upgrade.IsMaxLevel)
        {
            return false;
        }

        // 지금 레벨의 비용만큼 재화를 갖고 있어야 한다
        Currency cost = upgrade.Cost;
        return CurrencyManager.Instance.Get(cost.Type) >= cost;
    }

    public bool Execute(UpgradeType type)
    {
        // 살 수 없으면 아무것도 바꾸지 않는다
        if (!CanExecute(type))
        {
            return false;
        }

        // 레벨이 오르기 전에 지금 레벨의 비용을 먼저 낸다
        Currency cost = UpgradeManager.Instance.Get(type).Cost;
        if (!CurrencyManager.Instance.TrySpend(cost))
        {
            return false;
        }

        // 비용을 냈으면 레벨을 올린다
        return UpgradeManager.Instance.TryLevelUp(type);
    }
}

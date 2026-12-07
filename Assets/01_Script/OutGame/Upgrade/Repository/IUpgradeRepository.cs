// 업그레이드 레벨을 저장하고 불러오는 저장소의 약속
public interface IUpgradeRepository
{
    void Save(IReadOnlyUpgrade upgrade);
    Upgrade Load(UpgradeSpec spec);
}

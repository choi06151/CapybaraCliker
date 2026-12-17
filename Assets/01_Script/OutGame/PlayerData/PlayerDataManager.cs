using UnityEngine;

// 플레이어 데이터 저장소를 하나만 들고 있다가 재화와 업그레이드 매니저에게 나눠 주는 매니저
public class PlayerDataManager : SingletonBehavior<PlayerDataManager>
{
    private PlayerDataRepository _repository;

    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void Awake()
    {
        // 중복 인스턴스면 싱글턴이 스스로 지우므로 먼저 처리한다
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 통합 저장소를 만들고 씬이 바뀌어도 남긴다
        _repository = new PlayerDataRepository();
        DontDestroyOnLoad(gameObject);
    }
}

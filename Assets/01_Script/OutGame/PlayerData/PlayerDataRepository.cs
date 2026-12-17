using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 재화 잔액과 업그레이드 레벨을 한 PlayerData에 모아, 서버에서 불러오고 바뀔 때마다 서버에 저장하는 저장소
public class PlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private const string PlayerPath = "/player";

    // 들고 있는 플레이어 데이터
    private PlayerData _data = new PlayerData();

    // 서버가 누구의 요청인지 알아보는 액세스 토큰
    private readonly string _token;

    public PlayerDataRepository(string token)
    {
        _token = token;
    }

    public async UniTask LoadAsync()
    {
        // 서버에서 내 데이터를 받는다
        ServerResponse response = await ServerApi.GetAsync(PlayerPath, _token);

        // 실패하면 처음 상태로 시작하지 않도록 예외로 알린다
        if (!response.IsSuccess)
        {
            throw new Exception("서버 데이터 로드에 실패했습니다.");
        }

        // 받은 JSON을 플레이어 데이터로 바꿔 들고 있는다
        _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
    }

    public async UniTask SaveAsync()
    {
        // 들고 있는 데이터를 JSON으로 바꿔 서버에 보낸다
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync(PlayerPath, json, _token);

        // 실패하면 알린다
        if (!response.IsSuccess)
        {
            Debug.LogError("서버 저장에 실패했습니다.");
        }
    }

    public void Save(Currency currency)
    {
        // 재화 종류별 잔액을 담고 서버에 저장한다
        _data.currencies[currency.Type] = currency.Amount;
        SaveAsync().Forget();
    }

    public Currency Load(CurrencyType type)
    {
        // 담긴 잔액을 꺼낸다 (없으면 0)
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Upgrade upgrade)
    {
        // 업그레이드 종류별 레벨을 담고 서버에 저장한다
        _data.upgrades[upgrade.Type] = upgrade.Level;
        SaveAsync().Forget();
    }

    public int LoadLevel(UpgradeType type)
    {
        // 담긴 레벨을 꺼낸다 (없으면 0)
        return _data.upgrades.GetValueOrDefault(type);
    }
}

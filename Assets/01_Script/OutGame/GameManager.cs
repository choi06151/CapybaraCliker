using System;
using UnityEngine;

// 게임의 클릭 파워와 재화(골드, 젬)를 들고 있고, 재화가 바뀌면 이벤트로 알리는 클래스
public class GameManager : SingletonBehavior<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    public double ClickPower => _clickPower;

    [SerializeField] private double _autoPower = 1f;
    public double AutoPower => _autoPower;

    private double _gold = 0;
    public double Gold => _gold;

    private double _gem = 0;
    public double Gem => _gem;

    // 골드가 바뀔 때 새 골드 값을 넘겨 알린다
    public event Action<double> OnGoldChanged;

    // 젬이 바뀔 때 새 젬 값을 넘겨 알린다
    public event Action<double> OnGemChanged;

    public void GetGold(double amount)
    {
        AddGold(amount);
    }

    public void GetGem(double amount)
    {
        AddGem(amount);
    }

    public void UseGold(double amount)
    {
        AddGold(-amount);
    }

    public void UseGem(double amount)
    {
        AddGem(-amount);
    }

    private void AddGold(double amount)
    {
        // 변화가 없으면 알리지 않는다
        if (amount == 0)
        {
            return;
        }

        _gold += amount;
        OnGoldChanged?.Invoke(_gold);
    }

    private void AddGem(double amount)
    {
        // 변화가 없으면 알리지 않는다
        if (amount == 0)
        {
            return;
        }

        _gem += amount;
        OnGemChanged?.Invoke(_gem);
    }
}

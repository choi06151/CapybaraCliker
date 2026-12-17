using System;
using System.Collections.Generic;

// 서버와 주고 받을 플레이어 데이터(재화 잔액과 업그레이드 레벨)를 묶은 클래스
[Serializable]
public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new Dictionary<CurrencyType, double>();
    public Dictionary<UpgradeType, int> upgrades = new Dictionary<UpgradeType, int>();
}

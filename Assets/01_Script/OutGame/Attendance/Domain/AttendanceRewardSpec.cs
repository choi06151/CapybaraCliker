using System;
using UnityEngine;

// 출석 차수 하나의 보상 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다
[Serializable]
public class AttendanceRewardSpec
{
    [SerializeField] private int _day;
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // 보상을 받는 차수(1~7)
    public int Day => _day;

    // 보상으로 주는 재화 종류
    public CurrencyType CurrencyType => _currencyType;

    // 보상 금액
    public double Amount => _amount;

    // 보상을 재화 값 객체로 만들어 준다 (잘못된 값이면 Currency가 예외를 던진다)
    public Currency ToCurrency()
    {
        return new Currency(_currencyType, _amount);
    }
}

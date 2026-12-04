using UnityEngine;

// 게임의 클릭 파워와 자동 파워를 들고 있는 클래스
public class GameManager : SingletonBehavior<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    public double ClickPower => _clickPower;

    [SerializeField] private double _autoPower = 1f;
    public double AutoPower => _autoPower;
}

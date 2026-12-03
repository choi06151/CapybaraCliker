using UnityEngine;

// 한 번의 클릭에 대한 정보 (대미지, 맞은 위치, 직접/자동 구분)
public readonly struct SClickInfo
{
    public double Damage { get; }
    public Vector2 HitPoint { get; }
    public EClickType ClickType { get; }

    public SClickInfo(double damage, Vector2 hitPoint, EClickType clickType)
    {
        Damage = damage;
        HitPoint = hitPoint;
        ClickType = clickType;
    }
}

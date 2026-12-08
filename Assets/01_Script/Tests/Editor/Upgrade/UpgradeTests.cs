using System;
using NUnit.Framework;
using UnityEngine;

// Upgrade 엔티티가 정해 둔 규칙대로 동작하는지 확인하는 테스트.
public class UpgradeTests
{
    private const int MaxLevel = 5;

    // 테스트용 기획 값을 만든다 (기본 비용 100, 증가율 2, 레벨당 효과 3)
    private static UpgradeSpec CreateSpec()
    {
        // 직렬화 필드만 있는 Spec이라 JSON으로 값을 채운다
        string json = "{\"_type\":0,\"_name\":\"test\",\"_descriptionFormat\":\"{0}\","
            + "\"_costCurrencyType\":0,\"_baseCost\":100,\"_costGrowthRate\":2,"
            + "\"_effectPerLevel\":3,\"_maxLevel\":" + MaxLevel + "}";
        return JsonUtility.FromJson<UpgradeSpec>(json);
    }

    [Test]
    public void 레벨이_0이면_비용은_기본_비용이다()
    {
        // 준비: 레벨 0 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec());

        // 확인: 비용이 기본 비용이다.
        Assert.That(upgrade.Cost.Amount, Is.EqualTo(100));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨 0 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec());

        // 실행: 레벨을 하나 올린다.
        upgrade.TryLevelUp();

        // 확인: 비용이 기본 비용 × 증가율이다.
        Assert.That(upgrade.Cost.Amount, Is.EqualTo(200));
    }

    [Test]
    public void 레벨이_3이면_효과는_레벨당_효과의_3배다()
    {
        // 준비: 레벨 3 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 3);

        // 확인: 효과가 레벨당 효과 × 레벨이다.
        Assert.That(upgrade.Effect, Is.EqualTo(9));
    }

    [Test]
    public void 최대_레벨이면_레벨이_오르지_않는다()
    {
        // 준비: 최대 레벨 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 그대로다.
        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 실행·확인: 음수 레벨로 만들면 예외가 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), -1));
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 실행·확인: 최대 레벨보다 큰 레벨로 만들면 예외가 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(CreateSpec(), MaxLevel + 1));
    }
}

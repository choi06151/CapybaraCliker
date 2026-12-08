using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// AttendanceRewardTable과 AttendanceRewardSpec이 보상 표 검증 규칙대로 동작하는지 확인하는 테스트.
public class AttendanceRewardTableTests
{
    // 테스트용 보상 한 줄을 만든다 (JsonUtility로 틀을 만들고 금액은 리플렉션으로 넣어 NaN·무한대도 넣을 수 있게 한다)
    private static AttendanceRewardSpec CreateSpec(int day, CurrencyType type, double amount)
    {
        string json = "{\"_day\":" + day + ",\"_currencyType\":" + (int)type + ",\"_amount\":0}";
        AttendanceRewardSpec spec = JsonUtility.FromJson<AttendanceRewardSpec>(json);
        FieldInfo amountField = typeof(AttendanceRewardSpec).GetField("_amount", BindingFlags.NonPublic | BindingFlags.Instance);
        amountField.SetValue(spec, amount);
        return spec;
    }

    // 1~7일차가 한 번씩 있는 올바른 보상 표를 만든다 (3, 6, 7일차는 젬 5, 나머지는 골드 100)
    private static List<AttendanceRewardSpec> CreateValidSpecs()
    {
        return new List<AttendanceRewardSpec>
        {
            CreateSpec(1, CurrencyType.Gold, 100),
            CreateSpec(2, CurrencyType.Gold, 100),
            CreateSpec(3, CurrencyType.Gem, 5),
            CreateSpec(4, CurrencyType.Gold, 100),
            CreateSpec(5, CurrencyType.Gold, 100),
            CreateSpec(6, CurrencyType.Gem, 5),
            CreateSpec(7, CurrencyType.Gem, 5)
        };
    }

    [Test]
    public void 차수가_1부터_7까지_한_번씩_있으면_예외_없이_만들어진다()
    {
        // 준비: 1~7일차가 한 번씩 있는 줄 목록을 만든다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();

        // 확인: 표를 만들어도 예외가 나지 않는다.
        Assert.DoesNotThrow(() => new AttendanceRewardTable(specs));
    }

    [Test]
    public void 줄_순서가_뒤섞여_있어도_예외_없이_만들어진다()
    {
        // 준비: 1~7일차 줄의 순서를 뒤집는다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs.Reverse();

        // 확인: 표를 만들어도 예외가 나지 않는다.
        Assert.DoesNotThrow(() => new AttendanceRewardTable(specs));
    }

    [Test]
    public void 차수_3의_보상이_젬_5이면_젬_5를_돌려준다()
    {
        // 준비: 3일차가 젬 5인 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidSpecs());

        // 실행: 3일차 보상을 묻는다.
        Currency reward = table.GetReward(3);

        // 확인: 젬 5가 돌아온다.
        Assert.That(reward.Type, Is.EqualTo(CurrencyType.Gem));
        Assert.That(reward.Amount, Is.EqualTo(5));
    }

    [Test]
    public void 차수_1의_보상이_골드_100이면_골드_100을_돌려준다()
    {
        // 준비: 1일차가 골드 100인 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidSpecs());

        // 실행: 1일차 보상을 묻는다.
        Currency reward = table.GetReward(1);

        // 확인: 골드 100이 돌아온다.
        Assert.That(reward.Type, Is.EqualTo(CurrencyType.Gold));
        Assert.That(reward.Amount, Is.EqualTo(100));
    }

    [Test]
    public void 마지막_차수인_7일차를_물으면_그_차수의_보상을_돌려준다()
    {
        // 준비: 7일차가 젬 5인 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidSpecs());

        // 실행: 마지막 차수의 보상을 묻는다.
        Currency reward = table.GetReward(7);

        // 확인: 7일차의 젬 5가 돌아온다.
        Assert.That(reward.Type, Is.EqualTo(CurrencyType.Gem));
        Assert.That(reward.Amount, Is.EqualTo(5));
    }

    [Test]
    public void 보상_금액이_0인_줄이_있어도_예외_없이_만들어진다()
    {
        // 준비: 2일차 금액이 0인 줄 목록을 만든다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs[1] = CreateSpec(2, CurrencyType.Gold, 0);

        // 확인: 표를 만들어도 예외가 나지 않는다.
        Assert.DoesNotThrow(() => new AttendanceRewardTable(specs));
    }

    [Test]
    public void 줄_목록이_null이면_ArgumentNullException이_난다()
    {
        // 확인: 줄 목록에 null을 넘기면 ArgumentNullException이 난다.
        Assert.Throws<ArgumentNullException>(() => new AttendanceRewardTable(null));
    }

    [Test]
    public void 줄_중에_null이_있으면_InvalidOperationException이_난다()
    {
        // 준비: 3일차 자리에 null이 들어 있는 줄 목록을 만든다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs[2] = null;

        // 확인: 비어 있는 줄이 있으므로 InvalidOperationException이 난다.
        Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(specs));
    }

    [Test]
    public void 차수가_0인_줄이_있으면_0을_담은_InvalidOperationException이_난다()
    {
        // 준비: 1일차 자리에 차수가 0인 줄을 넣는다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs[0] = CreateSpec(0, CurrencyType.Gold, 100);

        // 실행: 표를 만든다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(specs));

        // 확인: 메시지에 문제 차수 0이 들어 있다.
        Assert.That(exception.Message, Does.Contain("0"));
    }

    [Test]
    public void 차수가_8인_줄이_있으면_8을_담은_InvalidOperationException이_난다()
    {
        // 준비: 7일차 자리에 차수가 8인 줄을 넣는다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs[6] = CreateSpec(8, CurrencyType.Gem, 5);

        // 실행: 표를 만든다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(specs));

        // 확인: 메시지에 문제 차수 8이 들어 있다.
        Assert.That(exception.Message, Does.Contain("8"));
    }

    [Test]
    public void 같은_차수가_두_번_있으면_겹친_차수를_담은_InvalidOperationException이_난다()
    {
        // 준비: 6일차 자리에 5일차 줄을 한 번 더 넣는다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs[5] = CreateSpec(5, CurrencyType.Gold, 100);

        // 실행: 표를 만든다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(specs));

        // 확인: 메시지에 겹친 차수 5가 들어 있다.
        Assert.That(exception.Message, Does.Contain("5"));
    }

    [Test]
    public void 차수_4가_빠져_있으면_4를_담은_InvalidOperationException이_난다()
    {
        // 준비: 4일차 줄을 뺀 목록을 만든다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs.RemoveAt(3);

        // 실행: 표를 만든다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => new AttendanceRewardTable(specs));

        // 확인: 메시지에 빠진 차수 4가 들어 있다.
        Assert.That(exception.Message, Does.Contain("4"));
    }

    [Test]
    public void 보상_금액이_음수인_줄이_있으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 2일차 금액이 음수인 줄 목록을 만든다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs[1] = CreateSpec(2, CurrencyType.Gold, -1);

        // 확인: 표를 만들면 ArgumentOutOfRangeException이 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceRewardTable(specs));
    }

    [Test]
    public void 보상_금액이_NaN인_줄이_있으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 2일차 금액이 NaN인 줄 목록을 만든다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs[1] = CreateSpec(2, CurrencyType.Gold, double.NaN);

        // 확인: 표를 만들면 ArgumentOutOfRangeException이 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceRewardTable(specs));
    }

    [Test]
    public void 보상_금액이_무한대인_줄이_있으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 2일차 금액이 무한대인 줄 목록을 만든다.
        List<AttendanceRewardSpec> specs = CreateValidSpecs();
        specs[1] = CreateSpec(2, CurrencyType.Gold, double.PositiveInfinity);

        // 확인: 표를 만들면 ArgumentOutOfRangeException이 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new AttendanceRewardTable(specs));
    }

    [Test]
    public void 차수_0을_물으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 올바른 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidSpecs());

        // 확인: 0일차 보상을 물으면 ArgumentOutOfRangeException이 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(0));
    }

    [Test]
    public void 차수_8을_물으면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 올바른 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidSpecs());

        // 확인: 8일차 보상을 물으면 ArgumentOutOfRangeException이 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(8));
    }

    [Test]
    public void 금액이_음수이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 금액이 음수인 보상 줄을 만든다.
        AttendanceRewardSpec spec = CreateSpec(1, CurrencyType.Gold, -1);

        // 확인: 재화로 바꾸면 ArgumentOutOfRangeException이 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => spec.ToCurrency());
    }

    [Test]
    public void 금액이_NaN이면_ArgumentOutOfRangeException이_난다()
    {
        // 준비: 금액이 NaN인 보상 줄을 만든다.
        AttendanceRewardSpec spec = CreateSpec(1, CurrencyType.Gold, double.NaN);

        // 확인: 재화로 바꾸면 ArgumentOutOfRangeException이 난다.
        Assert.Throws<ArgumentOutOfRangeException>(() => spec.ToCurrency());
    }
}

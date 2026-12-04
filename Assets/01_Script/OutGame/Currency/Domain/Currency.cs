using System;

// 재화 종류와 금액을 한 값으로 묶는 불변 값 객체
public readonly struct Currency : IEquatable<Currency>, IComparable<Currency>
{
    public CurrencyType Type { get; }
    public double Amount { get; }

    public bool IsZero => Amount == 0;

    public Currency(CurrencyType type, double amount)
    {
        // Count나 정의되지 않은 종류는 막는다
        if (type == CurrencyType.Count || !Enum.IsDefined(typeof(CurrencyType), type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "사용할 수 없는 재화 종류입니다.");
        }

        // NaN, 무한대, 음수는 막는다
        if (double.IsNaN(amount) || double.IsInfinity(amount) || amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "금액은 0 이상의 유한한 수여야 합니다.");
        }

        Type = type;
        Amount = amount;
    }

    public static Currency operator +(Currency left, Currency right)
    {
        // 같은 종류끼리만 더한다
        EnsureSameType(left, right);
        return new Currency(left.Type, left.Amount + right.Amount);
    }

    public static Currency operator -(Currency left, Currency right)
    {
        // 같은 종류끼리만 빼고, 음수가 되면 0에서 멈춘다
        EnsureSameType(left, right);
        return new Currency(left.Type, Math.Max(0, left.Amount - right.Amount));
    }

    public static Currency operator *(Currency currency, double multiplier)
    {
        // 배율이 음수, NaN, 무한대면 생성자가 막는다
        return new Currency(currency.Type, currency.Amount * multiplier);
    }

    public static bool operator <(Currency left, Currency right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(Currency left, Currency right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(Currency left, Currency right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(Currency left, Currency right)
    {
        return left.CompareTo(right) >= 0;
    }

    public static bool operator ==(Currency left, Currency right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Currency left, Currency right)
    {
        return !left.Equals(right);
    }

    public int CompareTo(Currency other)
    {
        // 같은 종류끼리만 크기를 비교한다
        EnsureSameType(this, other);
        return Amount.CompareTo(other.Amount);
    }

    public bool Equals(Currency other)
    {
        // 종류와 금액이 모두 같아야 같은 값이다
        return Type == other.Type && Amount == other.Amount;
    }

    public override bool Equals(object obj)
    {
        return obj is Currency other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Type, Amount);
    }

    public string ToFormattedString()
    {
        // 화면에 적는 글자는 금액을 줄여 적는 이 형식 하나만 쓴다
        return Amount.ToFormattedString();
    }

    public override string ToString()
    {
        return ToFormattedString();
    }

    private static void EnsureSameType(Currency left, Currency right)
    {
        // 종류가 다르면 계산하지 않는다
        if (left.Type != right.Type)
        {
            throw new InvalidOperationException($"재화 종류가 다릅니다: {left.Type}, {right.Type}");
        }
    }
}

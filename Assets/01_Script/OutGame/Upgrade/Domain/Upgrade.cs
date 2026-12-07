using System;

// 기획 값(UpgradeSpec) 하나와 지금 레벨을 들고 있는 업그레이드 엔티티. 종류(Type)로 서로를 구별한다
public class Upgrade : IReadOnlyUpgrade, IEquatable<Upgrade>
{
    public UpgradeSpec Spec { get; }
    public int Level { get; private set; }

    public UpgradeType Type => Spec.Type;

    // 지금 레벨에서 다음 레벨로 올리는 데 드는 비용 (기본 비용 × 비용 증가율^레벨)
    public Currency Cost => new Currency(Spec.CostCurrencyType, Spec.BaseCost * Math.Pow(Spec.CostGrowthRate, Level));

    // 지금 레벨의 효과 (레벨당 효과 × 레벨)
    public double Effect => Spec.EffectPerLevel * Level;

    public bool IsMaxLevel => Level >= Spec.MaxLevel;

    public Upgrade(UpgradeSpec spec, int level = 0)
    {
        // 기획 값이 말이 되는지 확인한다
        Validate(spec, level);

        Spec = spec;
        Level = level;
    }

    public bool TryLevelUp()
    {
        // 최대 레벨이면 올리지 않는다
        if (IsMaxLevel)
        {
            return false;
        }

        // 레벨을 하나 올린다
        Level++;
        return true;
    }

    public bool Equals(Upgrade other)
    {
        // 종류가 같으면 같은 업그레이드다
        return other != null && Type == other.Type;
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Upgrade);
    }

    public override int GetHashCode()
    {
        return Type.GetHashCode();
    }

    private static void Validate(UpgradeSpec spec, int level)
    {
        // 기획 값이 비어 있으면 안 된다
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "업그레이드 기획 값이 비어 있습니다.");
        }

        // 어떤 업그레이드의 값이 잘못됐는지 알 수 있게 이름을 앞에 붙인다
        string label = $"[{spec.Type}]";

        // 비용 재화 종류는 실제 재화여야 한다
        if (spec.CostCurrencyType == CurrencyType.Count || !Enum.IsDefined(typeof(CurrencyType), spec.CostCurrencyType))
        {
            throw new ArgumentException($"{label} 비용 재화 종류가 올바르지 않습니다: {spec.CostCurrencyType}");
        }

        // 기본 비용은 0보다 큰 유한한 수여야 한다
        if (!(spec.BaseCost > 0) || double.IsInfinity(spec.BaseCost))
        {
            throw new ArgumentException($"{label} 기본 비용은 0보다 큰 유한한 수여야 합니다: {spec.BaseCost}");
        }

        // 비용 증가율은 1보다 큰 유한한 수여야 한다
        if (!(spec.CostGrowthRate > 1) || double.IsInfinity(spec.CostGrowthRate))
        {
            throw new ArgumentException($"{label} 비용 증가율은 1보다 큰 유한한 수여야 합니다: {spec.CostGrowthRate}");
        }

        // 레벨당 효과는 0보다 큰 유한한 수여야 한다
        if (!(spec.EffectPerLevel > 0) || double.IsInfinity(spec.EffectPerLevel))
        {
            throw new ArgumentException($"{label} 레벨당 효과는 0보다 큰 유한한 수여야 합니다: {spec.EffectPerLevel}");
        }

        // 최대 레벨은 0보다 커야 한다
        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentException($"{label} 최대 레벨은 0보다 커야 합니다: {spec.MaxLevel}");
        }

        // 레벨은 0부터 최대 레벨까지여야 한다
        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, $"{label} 레벨은 0 이상 최대 레벨({spec.MaxLevel}) 이하여야 합니다.");
        }
    }
}

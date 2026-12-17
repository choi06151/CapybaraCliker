using System;
using System.Collections.Generic;
using UnityEngine;

// 업그레이드 다섯 종류의 지금 레벨을 들고 있고, 레벨이 오르면 이벤트로 알리는 클래스
public class UpgradeManager : SingletonBehavior<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    // 레벨을 저장하고 불러오는 저장소
    private IUpgradeRepository _repository;

    // 레벨이 오른 업그레이드를 넘겨 알린다
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    protected override void Awake()
    {
        // 중복 인스턴스면 싱글턴이 스스로 지우므로 먼저 처리한다
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 기획 테이블이 연결되어 있어야 한다
        if (_specTable == null)
        {
            throw new InvalidOperationException("UpgradeManager에 UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        // 다섯 종류가 한 번씩 있는지 확인한다
        ValidateTable();

        // 통합 저장소를 받는다
        _repository = PlayerDataManager.Instance.UpgradeRepository;

        // 테이블의 줄마다 저장된 레벨로 Upgrade를 만든다 (범위를 벗어난 레벨은 0~최대 레벨로 맞춘다)
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            int level = Mathf.Clamp(_repository.LoadLevel(spec.Type), 0, spec.MaxLevel);
            _upgrades.Add(spec.Type, new Upgrade(spec, level));
        }
    }

    // 클릭 파워: 저장하지 않고 읽을 때마다 업그레이드 효과로 계산한다
    public double ClickPower =>
        (1 + _upgrades[UpgradeType.ClickFlat].Effect)
        * (1 + _upgrades[UpgradeType.ClickPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    // 자동 파워: 저장하지 않고 읽을 때마다 업그레이드 효과로 계산한다
    public double AutoPower =>
        (1 + _upgrades[UpgradeType.AutoFlat].Effect)
        * (1 + _upgrades[UpgradeType.AutoPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이면 올리지 않는다
        if (!_upgrades[type].TryLevelUp())
        {
            return false;
        }

        // 올랐으면 저장하고 알린다
        _repository.Save(_upgrades[type]);
        OnUpgradeChanged?.Invoke(_upgrades[type]);
        return true;
    }

    private void ValidateTable()
    {
        // 종류별로 몇 줄 있는지 센다
        Dictionary<UpgradeType, int> counts = new Dictionary<UpgradeType, int>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            if (spec == null)
            {
                throw new InvalidOperationException("UpgradeSpecTableSO에 비어 있는 줄이 있습니다.");
            }

            counts.TryGetValue(spec.Type, out int count);
            counts[spec.Type] = count + 1;
        }

        // 빠진 종류와 겹친 종류를 모은다
        List<string> missing = new List<string>();
        List<string> duplicated = new List<string>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            counts.TryGetValue(type, out int count);
            if (count == 0)
            {
                missing.Add(type.ToString());
            }
            else if (count > 1)
            {
                duplicated.Add($"{type}({count}줄)");
            }
        }

        // 문제가 없으면 끝낸다
        if (missing.Count == 0 && duplicated.Count == 0)
        {
            return;
        }

        // 무엇이 빠졌고 무엇이 겹쳤는지 적어 던진다
        throw new InvalidOperationException(
            $"UpgradeSpecTableSO에는 업그레이드 종류가 한 번씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
    }
}

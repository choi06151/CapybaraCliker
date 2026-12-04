using System.Collections.Generic;
using UnityEngine;

// 업그레이드 기획 값(UpgradeSpec) 목록을 들고 있는 ScriptableObject
[CreateAssetMenu(fileName = "UpgradeSpecTable", menuName = "Capybara/Upgrade Spec Table")]
public class UpgradeSpecTableSO : ScriptableObject
{
    [SerializeField] private List<UpgradeSpec> _specs = new List<UpgradeSpec>();

    // 코드에서는 읽기만 하도록 읽기 전용 목록으로 내보낸다
    public IReadOnlyList<UpgradeSpec> Specs => _specs;
}

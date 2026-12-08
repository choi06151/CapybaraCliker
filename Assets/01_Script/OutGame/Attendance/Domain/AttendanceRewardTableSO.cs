using System.Collections.Generic;
using UnityEngine;

// 출석 7일치 보상 기획 값(AttendanceRewardSpec) 목록을 들고 있는 ScriptableObject
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "Capybara/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _specs = new List<AttendanceRewardSpec>();

    // 코드에서는 읽기만 하도록 읽기 전용 목록으로 내보낸다
    public IReadOnlyList<AttendanceRewardSpec> Specs => _specs;
}

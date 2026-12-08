using System;
using System.Collections.Generic;

// 7일치 보상 기획 값을 검증해 차수별로 들고 있는 읽기 전용 표 (UnityEngine을 참조하지 않는다)
public sealed class AttendanceRewardTable
{
    private readonly Dictionary<int, AttendanceRewardSpec> _rewards = new Dictionary<int, AttendanceRewardSpec>();

    // specs: AttendanceRewardTableSO.Specs를 그대로 넘긴다
    public AttendanceRewardTable(IReadOnlyList<AttendanceRewardSpec> specs)
    {
        // 줄 목록이 없으면 만들 수 없다
        if (specs == null)
        {
            throw new ArgumentNullException(nameof(specs));
        }

        // 줄마다 차수를 열쇠로 담는다 (검증은 해당 테스트가 올 때 더한다)
        foreach (AttendanceRewardSpec spec in specs)
        {
            // 비어 있는 줄은 만들 수 없다
            if (spec == null)
            {
                throw new InvalidOperationException("보상 표에 비어 있는 줄이 있습니다.");
            }

            // 차수가 1~7 밖이면 만들 수 없다
            if (spec.Day < 1 || spec.Day > Attendance.CycleLength)
            {
                throw new InvalidOperationException($"보상 표의 차수는 1~{Attendance.CycleLength}여야 합니다: {spec.Day}");
            }

            // 같은 차수가 두 번 있으면 만들 수 없다
            if (_rewards.ContainsKey(spec.Day))
            {
                throw new InvalidOperationException($"보상 표에 {spec.Day}일차가 겹칩니다.");
            }

            // 잘못된 재화 종류나 금액이면 Currency가 예외를 던진다
            spec.ToCurrency();

            _rewards.Add(spec.Day, spec);
        }

        // 빠진 차수가 있으면 만들 수 없다
        for (int day = 1; day <= Attendance.CycleLength; day++)
        {
            if (!_rewards.ContainsKey(day))
            {
                throw new InvalidOperationException($"보상 표에 {day}일차가 빠져 있습니다.");
            }
        }
    }

    // 차수(1~7)에 맞는 보상을 재화 값으로 돌려준다
    public Currency GetReward(int day)
    {
        // 차수가 1~7 밖이면 물을 수 없다
        if (day < 1 || day > Attendance.CycleLength)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"차수는 1~{Attendance.CycleLength}여야 합니다.");
        }

        // 차수에 맞는 줄을 재화 값으로 바꿔 돌려준다
        return _rewards[day].ToCurrency();
    }
}

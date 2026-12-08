using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 기록을 들고 있고, 하루에 한 번 출석하면 저장하고 이벤트로 알리는 클래스
public class AttendanceManager : SingletonBehavior<AttendanceManager>
{
    private static readonly DateTime EpochDate = new DateTime(1970, 1, 1);

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private readonly Dictionary<int, AttendanceRewardSpec> _rewards = new Dictionary<int, AttendanceRewardSpec>();

    // 로그인한 이메일이 없으면 저장소를 만들지 못하므로 null이고, 그때는 저장하지 않는다
    private IAttendanceRepository _repository;
    private Attendance _attendance;

    // 출석 기록이 바뀔 때 알린다
    public event Action OnAttendanceChanged;

    // 오늘 날짜를 기기 UTC 기준으로 센 날 수 (저장하지 않고 읽을 때마다 계산한다)
    public int Today => (int)(DateTime.UtcNow.Date - EpochDate).TotalDays;

    // 오늘 보상을 받을 수 있는지 (저장하지 않고 읽을 때마다 계산한다)
    public bool CanClaim => _attendance.CanClaim(Today);

    public IReadOnlyAttendance Record => _attendance;

    protected override void Awake()
    {
        // 중복 인스턴스면 싱글턴이 스스로 지우므로 먼저 처리한다
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 기획 테이블이 연결되어 있어야 한다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceManager에 AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 1~7일차가 한 번씩 있는지 확인하고 차수별로 담는다
        LoadRewards();

        // 로그인한 이메일이 있으면 계정마다 따로 저장하는 저장소로 기록을 불러온다
        string email = AccountManager.Instance != null ? AccountManager.Instance.LoggedInEmail : null;
        if (string.IsNullOrEmpty(email))
        {
            // 로그인 없이 시작했으면 경고만 남기고 저장 없이 처음 상태로 둔다
            Debug.LogWarning("로그인한 이메일이 없어 출석 기록을 저장하지 않습니다.");
            _attendance = new Attendance();
        }
        else
        {
            _repository = new PlayerPrefsAttendanceRepository(email);
            _attendance = _repository.Load();
        }
    }

    public Currency GetReward(int day)
    {
        // 차수에 맞는 보상을 재화 값으로 돌려준다
        return _rewards[day].ToCurrency();
    }

    public bool TryClaim(out int claimedDay)
    {
        // 오늘 받을 수 없으면 아무것도 바꾸지 않는다
        if (!_attendance.TryClaim(Today, out claimedDay))
        {
            return false;
        }

        // 받았으면 저장하고 알린다
        _repository?.Save(_attendance);
        OnAttendanceChanged?.Invoke();
        return true;
    }

    private void LoadRewards()
    {
        // 표의 줄마다 차수가 1~7이고 한 번씩만 있는지, 보상 값이 올바른지 확인한다
        foreach (AttendanceRewardSpec spec in _rewardTable.Specs)
        {
            if (spec == null)
            {
                throw new InvalidOperationException("AttendanceRewardTableSO에 비어 있는 줄이 있습니다.");
            }

            if (spec.Day < 1 || spec.Day > Attendance.CycleLength)
            {
                throw new InvalidOperationException($"AttendanceRewardTableSO의 차수는 1~{Attendance.CycleLength}여야 합니다: {spec.Day}");
            }

            if (_rewards.ContainsKey(spec.Day))
            {
                throw new InvalidOperationException($"AttendanceRewardTableSO에 {spec.Day}일차가 겹칩니다.");
            }

            // 잘못된 재화 종류나 금액이면 Currency가 예외를 던진다
            spec.ToCurrency();
            _rewards.Add(spec.Day, spec);
        }

        // 빠진 차수가 없어야 한다
        if (_rewards.Count != Attendance.CycleLength)
        {
            throw new InvalidOperationException($"AttendanceRewardTableSO에는 1~{Attendance.CycleLength}일차가 한 번씩 있어야 합니다.");
        }
    }
}

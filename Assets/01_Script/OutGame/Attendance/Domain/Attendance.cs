using System;

// 7일 주기 출석 기록(마지막으로 받은 차수와 날짜)을 들고, 하루에 한 번만 받는 규칙을 지키는 엔티티
public sealed class Attendance : IReadOnlyAttendance
{
    // 한 주기의 길이(일)
    public const int CycleLength = 7;

    // 한 번도 받지 않았을 때 날짜 자리에 넣는 값
    public const int NoDate = -1;

    public int LastClaimedDay { get; private set; }

    public int LastClaimedDate { get; private set; }

    // 한 번도 받지 않은 처음 상태를 만든다
    public Attendance() : this(0, NoDate)
    {
    }

    public Attendance(int lastClaimedDay, int lastClaimedDate)
    {
        // 차수는 0~7이어야 한다
        if (lastClaimedDay < 0 || lastClaimedDay > CycleLength)
        {
            throw new ArgumentOutOfRangeException(nameof(lastClaimedDay), lastClaimedDay, "차수는 0 이상 7 이하여야 합니다.");
        }

        // 받은 적이 없으면 날짜도 없어야 하고, 받은 적이 있으면 날짜가 0 이상이어야 한다
        bool hasClaimed = lastClaimedDay > 0;
        if (hasClaimed ? lastClaimedDate < 0 : lastClaimedDate != NoDate)
        {
            throw new ArgumentOutOfRangeException(nameof(lastClaimedDate), lastClaimedDate, "차수와 날짜가 서로 맞지 않습니다.");
        }

        LastClaimedDay = lastClaimedDay;
        LastClaimedDate = lastClaimedDate;
    }

    public bool CanClaim(int today)
    {
        // 마지막으로 받은 날보다 뒤여야 받을 수 있다 (같은 날과 시계를 되돌린 날은 받을 수 없다)
        return today >= 0 && today > LastClaimedDate;
    }

    public int GetNextDay()
    {
        // 7일차를 받았으면 다시 1일차가 되고, 아니면 다음 차수다 (빼먹은 날이 있어도 진행은 그대로다)
        return LastClaimedDay % CycleLength + 1;
    }

    public AttendanceSlotState GetSlotState(int day, int today)
    {
        // 주기가 끝나고 새 날이 되었으면 모든 칸을 처음 상태로 보인다
        int claimedUpTo = LastClaimedDay == CycleLength && today > LastClaimedDate ? 0 : LastClaimedDay;

        // 이미 받은 차수 이하면 받은 칸이다
        if (day <= claimedUpTo)
        {
            return AttendanceSlotState.Claimed;
        }

        // 바로 다음 차수이고 오늘 받을 수 있으면 받을 수 있는 칸이다
        if (day == claimedUpTo + 1 && CanClaim(today))
        {
            return AttendanceSlotState.Claimable;
        }

        // 나머지는 아직 잠긴 칸이다
        return AttendanceSlotState.Locked;
    }

    public bool TryClaim(int today, out int claimedDay)
    {
        // 받을 수 없으면 아무것도 바꾸지 않는다
        if (!CanClaim(today))
        {
            claimedDay = 0;
            return false;
        }

        // 다음 차수를 받은 것으로 기록한다
        claimedDay = GetNextDay();
        LastClaimedDay = claimedDay;
        LastClaimedDate = today;
        return true;
    }
}

// 출석 기록을 읽기만 하는 약속. 출석은 AttendanceManager.TryClaim으로만 바꾼다
public interface IReadOnlyAttendance
{
    // 마지막으로 받은 차수(1~7). 한 번도 받지 않았으면 0이다
    int LastClaimedDay { get; }

    // 마지막으로 받은 날짜(UTC 1970-01-01부터 센 날 수). 한 번도 받지 않았으면 -1이다
    int LastClaimedDate { get; }

    // 오늘(날 수)에 보상을 받을 수 있는지
    bool CanClaim(int today);

    // 다음에 받게 될 차수(1~7)
    int GetNextDay();

    // 오늘 기준으로 차수 칸이 어떤 모습이어야 하는지
    AttendanceSlotState GetSlotState(int day, int today);
}

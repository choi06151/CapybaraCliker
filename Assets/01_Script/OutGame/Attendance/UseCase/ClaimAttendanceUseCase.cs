// 오늘 출석 보상을 받을 수 있는지 확인하고, 출석을 기록한 뒤 보상 재화를 지급하는 유스케이스
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 오늘 아직 받지 않았을 때만 받을 수 있다
        return AttendanceManager.Instance.CanClaim;
    }

    public bool Execute()
    {
        // 받을 수 없으면 아무것도 바꾸지 않는다
        if (!CanExecute())
        {
            return false;
        }

        // 출석을 먼저 기록한다 (같은 날 보상이 두 번 나가지 않도록)
        if (!AttendanceManager.Instance.TryClaim(out int day))
        {
            return false;
        }

        // 기록했으면 그 차수의 보상 재화를 지급한다
        CurrencyManager.Instance.Add(AttendanceManager.Instance.GetReward(day));
        return true;
    }
}

// 출석 칸 하나가 화면에서 어떤 모습이어야 하는지 나타내는 종류
public enum AttendanceSlotState
{
    // 아직 받을 차례가 아닌 칸
    Locked,

    // 지금 받을 수 있는 칸
    Claimable,

    // 이미 받은 칸
    Claimed
}

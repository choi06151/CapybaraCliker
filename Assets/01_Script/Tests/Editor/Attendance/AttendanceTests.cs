using System;
using NUnit.Framework;

// Attendance 엔티티가 정해 둔 출석 규칙대로 동작하는지 확인하는 테스트.
public class AttendanceTests
{
    private const int Today = 100;

    [Test]
    public void 처음에는_오늘_받을_수_있고_1일차다()
    {
        // 준비: 한 번도 받지 않은 출석을 만든다.
        Attendance attendance = new Attendance();

        // 실행·확인: 오늘 받을 수 있고 다음 차수는 1일차다.
        Assert.That(attendance.CanClaim(Today), Is.True);
        Assert.That(attendance.GetNextDay(), Is.EqualTo(1));
    }

    [Test]
    public void 받으면_차수와_날짜가_기록된다()
    {
        // 준비: 처음 상태를 만든다.
        Attendance attendance = new Attendance();

        // 실행: 오늘 받는다.
        bool result = attendance.TryClaim(Today, out int day);

        // 확인: 1일차로 오늘 날짜가 기록된다.
        Assert.That(result, Is.True);
        Assert.That(day, Is.EqualTo(1));
        Assert.That(attendance.LastClaimedDay, Is.EqualTo(1));
        Assert.That(attendance.LastClaimedDate, Is.EqualTo(Today));
    }

    [Test]
    public void 같은_날_두_번_받을_수_없다()
    {
        // 준비: 오늘 한 번 받는다.
        Attendance attendance = new Attendance();
        attendance.TryClaim(Today, out _);

        // 실행: 같은 날 다시 받는다.
        bool result = attendance.TryClaim(Today, out int day);

        // 확인: 거절되고 기록은 그대로다.
        Assert.That(result, Is.False);
        Assert.That(day, Is.EqualTo(0));
        Assert.That(attendance.LastClaimedDay, Is.EqualTo(1));
    }

    [Test]
    public void 다음_날_받으면_다음_차수가_된다()
    {
        // 준비: 어제 1일차를 받았다.
        Attendance attendance = new Attendance(1, Today - 1);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out int day);

        // 확인: 2일차다.
        Assert.That(day, Is.EqualTo(2));
    }

    [Test]
    public void 며칠_빼먹어도_진행은_유지된다()
    {
        // 준비: 닷새 전에 3일차를 받았다.
        Attendance attendance = new Attendance(3, Today - 5);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out int day);

        // 확인: 4일차로 이어진다.
        Assert.That(day, Is.EqualTo(4));
    }

    [Test]
    public void 마지막_차수를_받은_다음에는_1일차로_돌아간다()
    {
        // 준비: 어제 7일차를 받았다.
        Attendance attendance = new Attendance(7, Today - 1);

        // 실행: 오늘 받는다.
        attendance.TryClaim(Today, out int day);

        // 확인: 1일차다.
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 시계를_되돌리면_받을_수_없다()
    {
        // 준비: 내일 날짜로 받은 기록이 있다.
        Attendance attendance = new Attendance(2, Today + 1);

        // 실행·확인: 오늘은 받을 수 없다.
        Assert.That(attendance.CanClaim(Today), Is.False);
    }

    [Test]
    public void 오늘_받았으면_다음_칸은_잠겨_있다()
    {
        // 준비: 오늘 2일차를 받았다.
        Attendance attendance = new Attendance(2, Today);

        // 실행·확인: 1~2일차는 받음, 3일차 이후는 잠김이다.
        Assert.That(attendance.GetSlotState(2, Today), Is.EqualTo(AttendanceSlotState.Claimed));
        Assert.That(attendance.GetSlotState(3, Today), Is.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void 어제_받았으면_다음_칸이_받을_수_있다()
    {
        // 준비: 어제 2일차를 받았다.
        Attendance attendance = new Attendance(2, Today - 1);

        // 실행·확인: 3일차가 받을 수 있는 칸이다.
        Assert.That(attendance.GetSlotState(3, Today), Is.EqualTo(AttendanceSlotState.Claimable));
        Assert.That(attendance.GetSlotState(4, Today), Is.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void 주기가_끝난_다음_날에는_모든_칸이_처음으로_돌아간다()
    {
        // 준비: 어제 7일차를 받았다.
        Attendance attendance = new Attendance(7, Today - 1);

        // 실행·확인: 1일차가 받을 수 있고 7일차는 더 이상 받음이 아니다.
        Assert.That(attendance.GetSlotState(1, Today), Is.EqualTo(AttendanceSlotState.Claimable));
        Assert.That(attendance.GetSlotState(7, Today), Is.EqualTo(AttendanceSlotState.Locked));
    }

    [Test]
    public void 맞지_않는_값으로는_만들_수_없다()
    {
        // 실행·확인: 차수 범위 밖, 받았는데 날짜 없음, 안 받았는데 날짜 있음은 모두 예외다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(8, Today));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1, Today));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(1, Attendance.NoDate));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(0, Today));
    }
}

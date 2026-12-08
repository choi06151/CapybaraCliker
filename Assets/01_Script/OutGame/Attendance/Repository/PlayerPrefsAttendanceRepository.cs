using System;
using System.Globalization;
using UnityEngine;

// 출석 기록을 계정(이메일)마다 따로 PlayerPrefs에 저장하고 불러오는 클래스 (서버가 생기면 다른 구현체로 바꾼다)
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string KeyPrefix = "Attendance_";
    private const char Separator = ':';

    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 계정을 구별할 수 없으므로 만들 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public void Save(Attendance attendance)
    {
        // 차수와 날짜를 한 문자열로 묶어 저장해, 둘이 따로 어긋나지 않게 한다
        string value = attendance.LastClaimedDay.ToString(CultureInfo.InvariantCulture)
            + Separator
            + attendance.LastClaimedDate.ToString(CultureInfo.InvariantCulture);
        PlayerPrefs.SetString(GetKey(), value);

        // 앱이 갑자기 꺼져도 잃지 않도록 바로 디스크에 쓴다
        PlayerPrefs.Save();
    }

    public Attendance Load()
    {
        // 저장된 값이 없으면 처음 상태로 시작한다
        string saved = PlayerPrefs.GetString(GetKey(), string.Empty);
        if (string.IsNullOrEmpty(saved))
        {
            return new Attendance();
        }

        // 형식이 깨졌으면 처음 상태로 되돌린다
        string[] parts = saved.Split(Separator);
        if (parts.Length != 2
            || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int day)
            || !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int date))
        {
            return new Attendance();
        }

        // 값이 규칙에 맞지 않아도 처음 상태로 되돌린다
        try
        {
            return new Attendance(day, date);
        }
        catch (ArgumentOutOfRangeException)
        {
            return new Attendance();
        }
    }

    private string GetKey()
    {
        // 계정마다 다른 키를 만든다
        return KeyPrefix + _email;
    }
}

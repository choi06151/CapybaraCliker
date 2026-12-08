using System.Text.RegularExpressions;

// 이메일이 규칙을 지키는지 확인하는 명세. 검사에 실패하면 ErrorMessage에 까닭이 남는다.
public sealed class EmailSpecification : ISpecification<string>
{
    // 「이름@도메인.끝」 꼴: 공백과 @가 없는 이름, 점으로 이어진 도메인.
    private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$", RegexOptions.Compiled);

    // 마지막 검사에서 어긴 규칙의 안내 글이다. 지켰으면 빈 글이다.
    public string ErrorMessage { get; private set; } = string.Empty;

    public bool IsSatisfiedBy(string email)
    {
        // 앞뒤 공백은 가입할 때 지우므로 지운 값으로 검사한다
        string trimmed = email == null ? string.Empty : email.Trim();

        // 비어 있으면 막는다
        if (trimmed.Length == 0)
        {
            ErrorMessage = "이메일을 입력해 주세요.";
            return false;
        }

        // 「이름@도메인.끝」 꼴이 아니면 막는다
        if (!EmailPattern.IsMatch(trimmed))
        {
            ErrorMessage = "이메일은 「이름@도메인.끝」 꼴이어야 합니다.";
            return false;
        }

        // 모든 규칙을 지켰다
        ErrorMessage = string.Empty;
        return true;
    }
}

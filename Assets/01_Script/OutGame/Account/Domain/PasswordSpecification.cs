// 비밀번호가 규칙(8~30자, 영문과 숫자 하나 이상씩)을 지키는지 확인하는 명세. 검사에 실패하면 ErrorMessage에 까닭이 남는다.
public sealed class PasswordSpecification : ISpecification<string>
{
    public const int MinLength = 8;
    public const int MaxLength = 30;

    // 마지막 검사에서 어긴 규칙의 안내 글이다. 지켰으면 빈 글이다.
    public string ErrorMessage { get; private set; } = string.Empty;

    public bool IsSatisfiedBy(string password)
    {
        // 비어 있으면 막는다
        if (string.IsNullOrEmpty(password))
        {
            ErrorMessage = "비밀번호를 입력해 주세요.";
            return false;
        }

        // 길이가 8~30자인지 본다
        if (password.Length < MinLength || password.Length > MaxLength)
        {
            ErrorMessage = $"비밀번호는 {MinLength}~{MaxLength}자여야 합니다.";
            return false;
        }

        // 영문과 숫자가 하나 이상씩 있는지 센다
        bool hasLetter = false;
        bool hasDigit = false;
        foreach (char c in password)
        {
            if (c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z')
            {
                hasLetter = true;
            }
            else if (c >= '0' && c <= '9')
            {
                hasDigit = true;
            }
        }

        // 영문이 없으면 막는다
        if (!hasLetter)
        {
            ErrorMessage = "비밀번호에는 영문이 하나 이상 있어야 합니다.";
            return false;
        }

        // 숫자가 없으면 막는다
        if (!hasDigit)
        {
            ErrorMessage = "비밀번호에는 숫자가 하나 이상 있어야 합니다.";
            return false;
        }

        // 모든 규칙을 지켰다
        ErrorMessage = string.Empty;
        return true;
    }
}

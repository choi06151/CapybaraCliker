// 계정을 저장하고 가입·로그인을 확인하는 인증 서비스의 약속
public interface IAuthService
{
    // 로그인 중인 이메일이다. 로그인 중이 아니면 null이다.
    string LoggedInEmail { get; }

    AuthResult SignUp(Account account);

    AuthResult LogIn(Account account);

    void LogOut();
}

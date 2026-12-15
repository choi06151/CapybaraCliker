using Cysharp.Threading.Tasks;

// 서버에 가입·로그인·로그아웃을 요청하는 인증 서비스의 약속
public interface IAuthService
{
    UniTask<AuthResult> SignUpAsync(Account account);

    UniTask<AuthResult> LogInAsync(Account account);

    UniTask LogOutAsync();
}

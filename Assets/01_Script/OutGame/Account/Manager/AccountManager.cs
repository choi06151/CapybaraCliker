using System;
using Cysharp.Threading.Tasks;

// 지금 로그인한 계정을 들고 있고, 가입·로그인·로그아웃을 처리해 바뀌면 이벤트로 알리는 클래스
public class AccountManager : SingletonBehavior<AccountManager>
{
    private readonly IAuthService _authService = new ServerAuthService();

    // 로그인 중인 이메일이다. 로그인 중이 아니면 null이다.
    public string LoggedInEmail { get; private set; }

    // 로그인하면 서버가 준 액세스 토큰이다. 로그인 중이 아니면 null이다.
    public string AccessToken { get; private set; }

    public bool IsLoggedIn => LoggedInEmail != null;

    // 로그인 상태가 바뀔 때 알린다
    public event Action OnLoginStateChanged;

    public async UniTask<AuthResult> TrySignUpAsync(Account account)
    {
        // 가입만 하고 로그인 상태는 바꾸지 않는다
        return await _authService.SignUpAsync(account);
    }

    public async UniTask<AuthResult> TryLogInAsync(Account account)
    {
        // 서버가 확인하고, 성공했을 때만 로그인 상태를 바꾼다
        AuthResult result = await _authService.LogInAsync(account);
        if (result.IsSuccess)
        {
            LoggedInEmail = account.Email;
            AccessToken = result.AccessToken;
            OnLoginStateChanged?.Invoke();
        }

        return result;
    }

    public async UniTask LogOutAsync()
    {
        // 로그인 중이 아니면 바꿀 것이 없다
        if (!IsLoggedIn)
        {
            return;
        }

        // 로그인 상태를 먼저 지우고 알린 뒤, 서버에 세션을 지우라고 알린다
        LoggedInEmail = null;
        AccessToken = null;
        OnLoginStateChanged?.Invoke();
        await _authService.LogOutAsync();
    }
}

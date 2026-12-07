using System;

// 지금 로그인한 계정을 들고 있고, 가입·로그인·로그아웃을 처리해 바뀌면 이벤트로 알리는 클래스
public class AccountManager : SingletonBehavior<AccountManager>
{
    private readonly IAuthService _authService = new PlayerPrefsAuthService();

    // 로그인 중인 이메일이다. 로그인 중이 아니면 null이다.
    public string LoggedInEmail { get; private set; }

    public bool IsLoggedIn => LoggedInEmail != null;

    // 로그인 상태가 바뀔 때 알린다
    public event Action OnLoginStateChanged;

    protected override void Awake()
    {
        // 중복 인스턴스면 싱글턴이 스스로 지우므로 먼저 처리한다
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        // 장면이 바뀌어도 로그인한 계정이 사라지지 않게 한다 (DontDestroyOnLoad는 최상위 오브젝트에만 먹으므로 부모에서 떼어 낸다)
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        // 저장된 로그인 상태를 불러온다
        LoggedInEmail = _authService.LoggedInEmail;
    }

    public AuthResult TrySignUp(Account account)
    {
        // 가입만 하고 로그인 상태는 바꾸지 않는다
        return _authService.SignUp(account);
    }

    public AuthResult TryLogIn(Account account)
    {
        // 서비스가 확인하고, 성공했을 때만 로그인 상태를 바꾼다
        AuthResult result = _authService.LogIn(account);
        if (result.IsSuccess)
        {
            LoggedInEmail = account.Email;
            OnLoginStateChanged?.Invoke();
        }

        return result;
    }

    public void LogOut()
    {
        // 로그인 중이 아니면 바꿀 것이 없다
        if (!IsLoggedIn)
        {
            return;
        }

        // 저장된 로그인을 지우고 알린다
        _authService.LogOut();
        LoggedInEmail = null;
        OnLoginStateChanged?.Invoke();
    }
}

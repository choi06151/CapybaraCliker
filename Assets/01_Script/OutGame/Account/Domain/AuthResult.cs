// 가입이나 로그인의 결과(성공, 또는 실패한 까닭)를 담은, 만든 뒤에는 바뀌지 않는 객체
public sealed class AuthResult
{
    public bool IsSuccess { get; }

    // 성공이면 null이다
    public AuthFailReason? FailReason { get; }

    // 로그인에 성공했을 때 서버가 준 액세스 토큰이다. 아니면 null이다.
    public string AccessToken { get; }

    private AuthResult(bool isSuccess, AuthFailReason? failReason, string accessToken)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
        AccessToken = accessToken;
    }

    public static AuthResult Success(string accessToken = null)
    {
        // 실패 까닭 없이 성공 결과를 만든다
        return new AuthResult(true, null, accessToken);
    }

    public static AuthResult Fail(AuthFailReason reason)
    {
        // 실패한 까닭을 담아 실패 결과를 만든다
        return new AuthResult(false, reason, null);
    }
}

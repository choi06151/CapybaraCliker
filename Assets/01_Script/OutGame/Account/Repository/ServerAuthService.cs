using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 서버의 /auth API로 가입·로그인·로그아웃을 요청하는 클래스
public class ServerAuthService : IAuthService
{
    private const string RegisterPath = "/auth/register";
    private const string LoginPath = "/auth/login";

    // 서버가 상태 코드로 알려 주는 실패
    private const long EmailAlreadyExistsCode = 400;
    private const long LoginFailedCode = 401;

    // 로그인하면 서버가 준 세션 토큰이다. 로그인 중이 아니면 null이다.
    private string _token;

    // 이메일과 비밀번호를 서버에 보내는 JSON 모양
    [Serializable]
    private class AuthRequestDto
    {
        public string email;
        public string password;
    }

    // 로그인 성공 때 서버가 돌려주는 JSON 모양
    [Serializable]
    private class LoginResponseDto
    {
        public string email;
        public string access_token;
    }

    public async UniTask<AuthResult> SignUpAsync(Account account)
    {
        // 서버에 가입을 요청한다
        ServerResponse response = await ServerApi.PostAsync(RegisterPath, ToJson(account));

        // 성공이면 가입만 하고 로그인 상태는 바꾸지 않는다
        if (response.IsSuccess)
        {
            return AuthResult.Success();
        }

        // 이미 가입한 이메일이면 그 까닭을 돌려준다
        if (response.StatusCode == EmailAlreadyExistsCode)
        {
            return AuthResult.Fail(AuthFailReason.EmailAlreadyExists);
        }

        return AuthResult.Fail(AuthFailReason.ServerError);
    }

    public async UniTask<AuthResult> LogInAsync(Account account)
    {
        // 서버에 로그인을 요청한다
        ServerResponse response = await ServerApi.PostAsync(LoginPath, ToJson(account));

        // 성공이면 서버가 준 세션 토큰을 들고 있는다
        if (response.IsSuccess)
        {
            _token = JsonUtility.FromJson<LoginResponseDto>(response.Body).access_token;
            return AuthResult.Success(_token);
        }

        // 서버는 없는 이메일과 틀린 비밀번호를 구별하지 않고 401 하나로 알려 준다
        if (response.StatusCode == LoginFailedCode)
        {
            return AuthResult.Fail(AuthFailReason.AccountNotFound);
        }

        return AuthResult.Fail(AuthFailReason.ServerError);
    }

    public UniTask LogOutAsync()
    {
        // 서버에는 로그아웃 요청이 없으므로 들고 있던 토큰만 버린다
        _token = null;
        return UniTask.CompletedTask;
    }

    private static string ToJson(Account account)
    {
        // 계정을 서버가 받는 JSON으로 바꾼다
        return JsonUtility.ToJson(new AuthRequestDto { email = account.Email, password = account.Password });
    }
}

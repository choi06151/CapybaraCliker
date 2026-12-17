using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 서버의 /auth API로 가입·로그인·로그아웃을 요청하는 클래스
public class ServerAuthService : IAuthService
{
    private const string RegisterPath = "/auth/register";
    private const string LoginPath = "/auth/login";
    private const string LogoutPath = "/auth/logout";

    // 서버가 상태 코드로 알려 주는 실패
    private const long EmailAlreadyExistsCode = 409;
    private const long AccountNotFoundCode = 404;
    private const long WrongPasswordCode = 401;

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

    // 로그아웃할 때 서버에 보내는 JSON 모양
    [Serializable]
    private class LogoutRequestDto
    {
        public string token;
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

        // 서버가 알려 준 상태 코드에 맞는 까닭을 돌려준다
        switch (response.StatusCode)
        {
            case AccountNotFoundCode:
                return AuthResult.Fail(AuthFailReason.AccountNotFound);
            case WrongPasswordCode:
                return AuthResult.Fail(AuthFailReason.WrongPassword);
            default:
                return AuthResult.Fail(AuthFailReason.ServerError);
        }
    }

    public async UniTask LogOutAsync()
    {
        // 로그인 중이 아니면 보낼 것이 없다
        if (_token == null)
        {
            return;
        }

        // 서버에 세션을 지우라고 알리고, 응답과 상관없이 토큰은 버린다
        string json = JsonUtility.ToJson(new LogoutRequestDto { token = _token });
        _token = null;
        await ServerApi.PostAsync(LogoutPath, json);
    }

    private static string ToJson(Account account)
    {
        // 계정을 서버가 받는 JSON으로 바꾼다
        return JsonUtility.ToJson(new AuthRequestDto { email = account.Email, password = account.Password });
    }
}

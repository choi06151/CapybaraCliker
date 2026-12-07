using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

// 계정을 PlayerPrefs에 저장하고 가입·로그인을 확인하는 클래스 (서버가 생기면 다른 구현체로 바꾼다)
public class PlayerPrefsAuthService : IAuthService
{
    private const string PasswordKeyPrefix = "Account_Password_";
    private const string LoggedInKey = "Account_LoggedIn";

    public string LoggedInEmail
    {
        get
        {
            // 저장된 로그인 이메일이 없으면 로그인 중이 아니다
            string email = PlayerPrefs.GetString(LoggedInKey, string.Empty);
            return string.IsNullOrEmpty(email) ? null : email;
        }
    }

    public AuthResult SignUp(Account account)
    {
        // 이미 가입한 이메일이면 거절한다
        string key = GetPasswordKey(account.Email);
        if (PlayerPrefs.HasKey(key))
        {
            return AuthResult.Fail(AuthFailReason.EmailAlreadyExists);
        }

        // 비밀번호는 원문 대신 해시로 저장한다
        PlayerPrefs.SetString(key, Hash(account));
        PlayerPrefs.Save();
        return AuthResult.Success();
    }

    public AuthResult LogIn(Account account)
    {
        // 가입하지 않은 이메일이면 거절한다
        string key = GetPasswordKey(account.Email);
        if (!PlayerPrefs.HasKey(key))
        {
            return AuthResult.Fail(AuthFailReason.AccountNotFound);
        }

        // 비밀번호가 다르면 거절한다
        if (PlayerPrefs.GetString(key) != Hash(account))
        {
            return AuthResult.Fail(AuthFailReason.WrongPassword);
        }

        // 로그인한 이메일을 저장한다
        PlayerPrefs.SetString(LoggedInKey, account.Email);
        PlayerPrefs.Save();
        return AuthResult.Success();
    }

    public void LogOut()
    {
        // 로그인한 이메일을 지운다
        PlayerPrefs.DeleteKey(LoggedInKey);
        PlayerPrefs.Save();
    }

    private static string GetPasswordKey(string email)
    {
        // 이메일마다 다른 키를 만든다
        return PasswordKeyPrefix + email;
    }

    private static string Hash(Account account)
    {
        // 이메일을 섞어 SHA256 해시를 만든다
        byte[] bytes = Encoding.UTF8.GetBytes(account.Email + ":" + account.Password);
        using (SHA256 sha256 = SHA256.Create())
        {
            return Convert.ToBase64String(sha256.ComputeHash(bytes));
        }
    }
}

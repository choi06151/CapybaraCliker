// 가입이나 로그인이 실패한 까닭
public enum AuthFailReason
{
    EmailAlreadyExists,
    AccountNotFound,
    WrongPassword,
    ServerError,
}

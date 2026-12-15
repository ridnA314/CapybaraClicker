using System;
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 가입한 계정을 PlayerPrefs에 저장하고, 그 정보로 로그인·로그아웃하는 로컬 인증 서비스.
public class LocalAuthService : IAuthService
{
    private const string AccountKeyPrefix = "Account_";
    private const string LoggedInEmailKey = "Account_LoggedInEmail";

    public UniTask<AuthResult> LogIn(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 이 이메일로 가입한 기록이 없으면 실패한다.
        string key = GetAccountKey(account.Email);
        if (!PlayerPrefs.HasKey(key))
        {
            return AuthResult.Fail(AuthFailReason.AccountNotFound);
        }

        // 저장된 비밀번호 해시와 다르면 실패한다.
        if (PlayerPrefs.GetString(key) != HashPassword(account))
        {
            return AuthResult.Fail(AuthFailReason.WrongPassword);
        }

        // 로그인한 이메일을 기록하고 디스크에 바로 저장한다.
        PlayerPrefs.SetString(LoggedInEmailKey, account.Email);
        PlayerPrefs.Save();
        return AuthResult.Success();
    }

    public UniTask<AuthResult> Register(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 이미 가입한 이메일이면 실패한다.
        string key = GetAccountKey(account.Email);
        if (PlayerPrefs.HasKey(key))
        {
            return AuthResult.Fail(AuthFailReason.EmailAlreadyExists);
        }

        // 비밀번호는 원문 대신 해시로 저장하고 디스크에 바로 기록한다.
        PlayerPrefs.SetString(key, HashPassword(account));
        PlayerPrefs.Save();
        return AuthResult.Success();
    }

    public void LogOut()
    {
        // 로그인한 이메일 기록을 지우고 디스크에 바로 저장한다.
        PlayerPrefs.DeleteKey(LoggedInEmailKey);
        PlayerPrefs.Save();
    }

    // 이메일마다 다른 PlayerPrefs 키를 만드는 유일한 곳.
    private static string GetAccountKey(string email)
    {
        return AccountKeyPrefix + email;
    }

    // 이메일을 섞은 비밀번호를 SHA-256 해시의 16진수 문자열로 만든다.
    private static string HashPassword(Account account)
    {
        // 같은 비밀번호라도 이메일마다 다른 해시가 되도록 이메일을 앞에 붙인다.
        byte[] bytes = Encoding.UTF8.GetBytes(account.Email + ":" + account.Password);

        // SHA-256으로 해시를 구한다.
        using SHA256 sha256 = SHA256.Create();
        byte[] hash = sha256.ComputeHash(bytes);

        // 바이트를 16진수 문자열로 바꿔 돌려준다.
        StringBuilder builder = new StringBuilder(hash.Length * 2);
        foreach (byte b in hash)
        {
            builder.Append(b.ToString("x2"));
        }

        return builder.ToString();
    }
}

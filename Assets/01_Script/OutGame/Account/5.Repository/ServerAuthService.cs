using System;
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerAuthService : IAuthService
{
    private const string AccountKeyPrefix = "Account_";

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 계정이 비어 있으면 처리불가
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 이 이메일로 Server에 로그인 시도
        string key = GetAccountKey(account.Email);
        if (!await TryLogin(account))
        {
            return await AuthResult.Fail(AuthFailReason.AccountNotFound);
        }

        return await AuthResult.Success();
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 계정이 비어 있으면 처리 불가
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 회원가입 시도
        if (!await TryRegister(account))
        {
            return await AuthResult.Fail(AuthFailReason.EmailAlreadyExists);
        }

        return await AuthResult.Success();
    }

    public void LogOut()
    {
        return;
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

    private async UniTask<bool> TryLogin(Account account)
    {
        AccountRequest requestData = new AccountRequest(GetAccountKey(account.Email), HashPassword(account));
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", data);

        if (response.IsSuccess)
        {
            Debug.Log(response.Body);
            return true;
        }

        Debug.Log($"failed! error code : {response.StatusCode}, message : {response.Body}");
        return false;
    }

    private async UniTask<bool> TryRegister(Account account)
    {
        AccountRequest requestData = new AccountRequest(GetAccountKey(account.Email), HashPassword(account));
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/register", data);

        if (response.IsSuccess)
        {
            Debug.Log(response.Body);
            return true;
        }

        Debug.Log($"failed! error code : {response.StatusCode}, message : {response.Body}");
        return false;
    }
}
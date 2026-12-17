using System;
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerAuthService : IAuthService
{
    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 계정이 비어 있으면 처리불가
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        // 이 이메일로 Server에 로그인 시도
        ServerResponse response = await LogintoServer(account);
        if (!response.IsSuccess)
        {
            Debug.Log($"failed! error code : {response.StatusCode}, message : {response.Body}");
            return await AuthResult.Fail(AuthFailReason.AccountNotFound);
        }

        LoginResponse login = JsonUtility.FromJson<LoginResponse>(response.Body);
        if (login == null || string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.access_token))
        {
            return await AuthResult.Fail(AuthFailReason.FailedCertification);
        }

        return await AuthResult.Success(login.email, login.access_token);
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

    private async UniTask<ServerResponse> LogintoServer(Account account)
    {
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", data);
        return response;
    }

    private async UniTask<bool> TryRegister(Account account)
    {
        AccountRequest requestData = new AccountRequest(account.Email, account.Password);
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
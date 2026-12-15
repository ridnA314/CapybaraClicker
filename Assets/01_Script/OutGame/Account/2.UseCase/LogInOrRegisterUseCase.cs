using Cysharp.Threading.Tasks;

// 처음 쓰는 이메일이면 가입하고, 이미 가입한 이메일이면 로그인하는 유스케이스 클래스.
public class LogInOrRegisterUseCase
{
    public async UniTask<AuthResult> Execute(string email, string password)
    {
        // 입력한 이메일과 비밀번호로 계정을 만든다.
        Account account = new Account(email, password);

        // 처음 쓰는 이메일이면 가입한다.
        AuthResult result = await AccountManager.Instance.Register(account);

        // 이미 가입한 이메일이면 그 계정으로 로그인한다.
        if (result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = await AccountManager.Instance.LogIn(account);
        }

        // 가입이나 로그인 결과를 돌려준다.
        return result;
    }
}

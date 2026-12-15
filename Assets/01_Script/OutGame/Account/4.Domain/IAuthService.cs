using Cysharp.Threading.Tasks;

// 계정 가입&로그인/로그아웃을 맡는 인증 서비스의 약속
public interface IAuthService
{
    //계정으로 로그인, 없는 이메일이거나 비밀번호가 다르면 실패 결과를 반환
    UniTask<AuthResult> LogIn(Account account);

    //새로운 계정의 가입, 이미 있는 이메일이면 실패 결과 반환
    UniTask<AuthResult> Register(Account account);

    //로그아웃
    void LogOut();
}
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;

    private void Start()
    {
        // 가입·로그인 유스케이스를 만든다.
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 버튼 클릭을 받을 함수를 연결한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnLoginButtonClicked()
    {
        // 두 칸의 글자로 가입하거나 로그인한다.
        AuthResult result = _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

        // 실패하면 이유를 안내 글에 적고 끝낸다.
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason.Value);
            return;
        }

        // 성공하면 로그인한 이메일을 안내 글과 Console에 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);
    }

    // 실패 이유를 화면에 보여 줄 한국어 문장으로 바꾼다.
    private static string GetFailMessage(AuthFailReason reason)
    {
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인하지 못했습니다.";
        }
    }
}

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받고, 성공하면 로딩 화면을 보이며 게임 씬을 여는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // 비동기 로딩은 0.9에서 멈췄다가 씬이 켜질 때 끝나므로 0.9를 100%로 본다.
    private const float LoadedProgress = 0.9f;

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;
    private bool _isLoading;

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
        // 이미 게임 씬을 불러오는 중이면 다시 하지 않는다.
        if (_isLoading)
        {
            return;
        }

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

        // 로딩 화면을 보이며 게임 씬을 불러온다.
        StartCoroutine(LoadGameScene());
    }

    private IEnumerator LoadGameScene()
    {
        // 불러오는 중임을 표시해 두 번 불러오지 않게 한다.
        _isLoading = true;

        // 로그인 패널을 끄고 로딩 패널을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 진행률을 0%에서 시작한다.
        ShowProgress(0f);

        // 게임 씬을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 보인다.
        while (!operation.isDone)
        {
            ShowProgress(Mathf.Clamp01(operation.progress / LoadedProgress));
            yield return null;
        }
    }

    // 진행률(0~1)을 슬라이더와 「72%」 같은 글자로 보인다.
    private void ShowProgress(float progress)
    {
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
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

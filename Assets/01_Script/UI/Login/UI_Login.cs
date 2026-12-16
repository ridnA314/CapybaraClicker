using System;
using System.Collections;
using System.Threading.Tasks;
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

    [SerializeField] private UI_AnnouncementPopup _announcementPopup;
    [SerializeField] private float _retryWaitTime = 1f;
    [SerializeField] private int _retryCount = 3;

    private readonly EmailSpecification _emailSpec = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpec = new PasswordSpecification();

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;
    private bool _isSceneLoading;

    private void Start()
    {
        // 가입·로그인 유스케이스를 만든다.
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

        // 두 칸의 글자가 바뀔 때마다 다시 검사한다.
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);

        // 로그인 버튼 클릭을 받을 함수를 연결한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 처음 입력값으로 한 번 검사한다. 빈 칸은 안내하지 않으므로 안내 글은 비고 버튼은 꺼진다.
        Validate();
    }

    private void OnInputChanged(string _)
    {
        // 어느 칸이 바뀌든 두 칸을 함께 다시 검사한다.
        Validate();
    }

    private void Validate()
    {
        // 두 칸이 각각 명세를 지키는지 본다.
        bool isEmailValid = _emailSpec.IsSatisfiedBy(_emailInput.text);
        bool isPasswordValid = _passwordSpec.IsSatisfiedBy(_passwordInput.text);

        // 글자를 넣은 칸만 이메일, 비밀번호 순으로 틀린 이유를 안내하고, 없으면 안내 글을 비운다.
        if (!isEmailValid && _emailInput.text.Length > 0)
        {
            _messageText.text = _emailSpec.ErrorMessage;
        }
        else if (!isPasswordValid && _passwordInput.text.Length > 0)
        {
            _messageText.text = _passwordSpec.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 두 칸이 모두 명세를 지킬 때만 로그인 버튼을 켠다.
        _loginButton.interactable = isEmailValid && isPasswordValid;
    }

    private void SetActiveLoginButton(bool isActive)
    {
        _loginButton.interactable = isActive;
    }

    private async void OnLoginButtonClicked()
    {
        //scene 로딩 중 중복 동작 방지
        if (_isSceneLoading)
        {
            return;
        }

        // 로그인 중 버튼 비활성화
        SetActiveLoginButton(false);

        // 두 칸의 글자로 가입하거나 로그인한다.
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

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

        // ToDo. if failed to load data because of several problems
        // 1. try again three times
        // 2. again failed after 1, announce failed popup -> derive to restart
        int retry;
        for (retry = 0; retry < _retryCount; retry++)
        {
            if (await TryLoad())
            {
                retry = 0;
                break;
            }

            await Task.Delay(TimeSpan.FromSeconds(_retryWaitTime));
        }

        if (retry > 0)
        {
            Debug.Log("Open Announcement Popup");
            _announcementPopup.Open();
            return;
        }

        // 로딩 화면을 보이며 게임 씬을 불러온다.
        StartCoroutine(LoadGameScene());
    }

    private static async Task<bool> TryLoad()
    {
        try
        {
            await PlayerDataManager.Instance.LoadAsync();
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("failed to load : " + e.Message);
            return false;
        }
    }

    private IEnumerator LoadGameScene()
    {
        SetActiveLoginButton(true);

        // 불러오는 중임을 표시해 두 번 불러오지 않게 한다.
        _isSceneLoading = true;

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
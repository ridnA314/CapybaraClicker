using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 팝업을 열고 닫으며, 칸 수량·남은 횟수·문구를 그리고 돌리기 버튼과 휠 회전을 처리하는 UI 클래스.
public class UI_RoulettePopup : MonoBehaviour
{
    // 돌릴 수 있을 때의 문구.
    private const string ReadyMessage = "룰렛을 돌려 보상을 받으세요.";

    // 남은 횟수가 0일 때의 문구.
    private const string DoneMessage = "내일 다시 오세요.";

    // 휠이 멈춘 뒤의 문구 형식. {0}은 받은 젬 수량이다.
    private const string RewardMessageFormat = "젬 {0} 획득!";

    // 남은 횟수 형식. {0}은 남은 횟수, {1}은 하루 최대 횟수다.
    private const string RemainingFormat = "남은 횟수: {0}/{1}";

    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_RouletteWheel _wheel;

    // 돌리기 유스케이스. 팝업이 꺼진 채 시작해 Open이 Start보다 먼저 불리므로 Awake에서 만든다.
    private SpinRouletteUseCase _spinUseCase;

    // 휠이 도는 중인지. 화면만 아는 상태다.
    private bool _isSpinning;

    // 필수 칸을 검사하고, 돌리기·닫기 버튼을 연결하고, 유스케이스를 만든다.
    private void Awake()
    {
        // 돌리기 유스케이스를 만든다.
        _spinUseCase = new SpinRouletteUseCase();

        // 칸 수량 텍스트가 칸 수만큼 연결되지 않았으면 알린다.
        if (_amountTexts == null || _amountTexts.Length != RouletteTable.SlotCount)
        {
            Debug.LogError($"{name}: UI_RoulettePopup의 Amount Texts 칸에 Amount0부터 {RouletteTable.SlotCount}개를 순서대로 넣어야 합니다.", this);
        }

        // 나머지 필수 칸이 비어 있으면 알린다.
        if (_remainingText == null || _messageText == null || _spinButton == null || _closeButton == null || _wheel == null)
        {
            Debug.LogError($"{name}: UI_RoulettePopup의 Remaining Text, Message Text, Spin Button, Close Button, Wheel 칸 중 비어 있는 것이 있습니다.", this);
            return;
        }

        // 돌리기 버튼은 유스케이스로, 닫기 버튼은 Close로 넘긴다.
        _spinButton.onClick.AddListener(OnSpinButtonClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        // 회전 중에 꺼져 코루틴이 멈췄더라도 다시 켜질 때 잠긴 채 남지 않게 푼다.
        _isSpinning = false;
    }

    private void Start()
    {
        // 룰렛 상태 이벤트와 돌림 이벤트를 구독한다.
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;
        RouletteManager.Instance.OnSpun += OnSpun;
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (RouletteManager.Instance == null)
        {
            return;
        }

        // 두 이벤트 구독을 해제한다.
        RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        RouletteManager.Instance.OnSpun -= OnSpun;
    }

    // 팝업을 켜고 현재 값으로 다시 그린다. 이미 열려 있으면 회전 중 상태와 문구를 건드리지 않게 아무것도 하지 않는다.
    public void Open()
    {
        // 이미 열려 있으면 그대로 둔다.
        if (gameObject.activeSelf)
        {
            return;
        }

        // 팝업을 켠다. 회전 잠금은 OnEnable이 푼다.
        gameObject.SetActive(true);

        // 칸 수량을 기획 값으로 채운다.
        for (int i = 0; i < _amountTexts.Length; i++)
        {
            _amountTexts[i].text = RouletteManager.Instance.GetReward(i).ToFormattedString();
        }

        // 남은 횟수와 버튼, 대기 문구를 그린다.
        RefreshCountAndButtons();
        _messageText.text = _spinUseCase.CanExecute() ? ReadyMessage : DoneMessage;
    }

    // 팝업을 끈다. 회전 중에는 닫지 않는다.
    public void Close()
    {
        // 휠이 도는 중이면 닫지 않는다.
        if (_isSpinning)
        {
            return;
        }

        // 팝업을 끈다.
        gameObject.SetActive(false);
    }

    private void OnSpinButtonClicked()
    {
        // 휠이 도는 중이면 누름을 무시한다.
        if (_isSpinning)
        {
            return;
        }

        // 돌리기를 유스케이스로 넘긴다. 결과는 이벤트로 받는다.
        _spinUseCase.Execute();
    }

    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 횟수가 바뀌었으니 남은 횟수와 버튼을 다시 그린다.
        RefreshCountAndButtons();
    }

    private void OnSpun(RouletteSpinResult result)
    {
        // 회전 중으로 두고 문구를 비운 뒤 버튼을 잠근다.
        _isSpinning = true;
        _messageText.text = string.Empty;
        RefreshCountAndButtons();

        // 뽑힌 칸을 목표로 휠을 돌리고, 멈추면 결과를 보인다.
        RouletteManager manager = RouletteManager.Instance;
        _wheel.Spin(result.Slot, manager.SpinDuration, manager.MinTurns, () => OnWheelStopped(result));
    }

    private void OnWheelStopped(RouletteSpinResult result)
    {
        // 회전을 끝내고 받은 젬을 문구로 보인다.
        _isSpinning = false;
        _messageText.text = string.Format(RewardMessageFormat, result.Reward.ToFormattedString());

        // 버튼을 다시 맞춘다.
        RefreshCountAndButtons();
    }

    private void RefreshCountAndButtons()
    {
        // 남은 횟수를 "남은 횟수: {남은}/{최대}"로 적는다.
        RouletteManager manager = RouletteManager.Instance;
        _remainingText.text = string.Format(RemainingFormat, manager.GetRemaining(), manager.Current.DailyMax);

        // 돌리기는 돌릴 수 있고 회전 중이 아닐 때만, 닫기는 회전 중이 아닐 때만 켠다.
        _spinButton.interactable = _spinUseCase.CanExecute() && !_isSpinning;
        _closeButton.interactable = !_isSpinning;
    }
}

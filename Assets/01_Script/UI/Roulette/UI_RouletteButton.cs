using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼을 누르면 룰렛 팝업을 열고, 남은 횟수가 있으면 RedDot을 켜는 UI 클래스. 자동으로 열지는 않는다.
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;
    [SerializeField] private GameObject _redDot;

    // 돌릴 수 있는지 묻는 돌리기 유스케이스. RedDot에 쓴다.
    private SpinRouletteUseCase _spinUseCase;

    private void Awake()
    {
        // 비어 있는 필수 칸이 있으면 알린다.
        if (_button == null || _popup == null || _redDot == null)
        {
            Debug.LogError($"{name}: UI_RouletteButton의 Button, Popup, RedDot 칸 중 비어 있는 것이 있습니다.", this);
        }

        // 돌리기 유스케이스를 만든다.
        _spinUseCase = new SpinRouletteUseCase();
    }

    private void Start()
    {
        // 버튼을 누르면 팝업을 연다.
        _button.onClick.AddListener(OnButtonClicked);

        // 룰렛 상태 이벤트를 구독한다.
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;

        // 현재 값으로 RedDot을 맞춘다.
        RefreshRedDot();
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (RouletteManager.Instance == null)
        {
            return;
        }

        // 룰렛 상태 이벤트 구독을 해제한다.
        RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
    }

    private void OnButtonClicked()
    {
        // 룰렛 팝업을 연다.
        _popup.Open();
    }

    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 횟수가 바뀌었으니 RedDot만 다시 맞춘다.
        RefreshRedDot();
    }

    private void RefreshRedDot()
    {
        // 돌릴 수 있을 때만 RedDot을 켠다.
        _redDot.SetActive(_spinUseCase.CanExecute());
    }
}

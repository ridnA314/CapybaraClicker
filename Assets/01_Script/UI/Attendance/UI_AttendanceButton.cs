using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 누르면 출석 팝업을 열고, 오늘 받을 수 있으면 RedDot을 켜고 GameScene에 들어올 때 팝업을 한 번 자동으로 여는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    // 받을 수 있는지 묻는 받기 유스케이스. RedDot과 자동 열기에 쓴다.
    private ClaimAttendanceUseCase _claimUseCase;

    private void Awake()
    {
        // 비어 있는 필수 칸이 있으면 어느 칸인지 알린다.
        if (_button == null || _popup == null || _redDot == null)
        {
            Debug.LogError($"{name}: UI_AttendanceButton의 Button, Popup, RedDot 칸 중 비어 있는 것이 있습니다.", this);
        }

        // 받기 유스케이스를 만든다.
        _claimUseCase = new ClaimAttendanceUseCase();
    }

    private void Start()
    {
        // 버튼을 누르면 팝업을 연다.
        _button.onClick.AddListener(OnButtonClicked);

        // 출석 변경 이벤트를 구독한다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;

        // 현재 값으로 RedDot을 맞춘다.
        RefreshRedDot();

        // 오늘 받을 수 있으면 팝업을 한 번 연다.
        if (_claimUseCase.CanExecute())
        {
            _popup.Open();
        }
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다.
        if (AttendanceManager.Instance == null)
        {
            return;
        }

        // 출석 변경 이벤트 구독을 해제한다.
        AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
    }

    private void OnButtonClicked()
    {
        // 출석 팝업을 연다.
        _popup.Open();
    }

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 출석이 바뀌었으니 RedDot만 다시 맞춘다.
        RefreshRedDot();
    }

    private void RefreshRedDot()
    {
        // 받을 수 있을 때만 RedDot을 켠다.
        _redDot.SetActive(_claimUseCase.CanExecute());
    }
}

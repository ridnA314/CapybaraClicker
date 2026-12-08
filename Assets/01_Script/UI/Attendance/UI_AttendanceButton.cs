using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 누르면 출석 팝업을 여는 UI 클래스. (이슈 4에서 RedDot과 자동 열기를 더한다)
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Awake()
    {
        // 비어 있는 필수 칸이 있으면 어느 칸인지 알린다.
        if (_button == null || _popup == null)
        {
            Debug.LogError($"{name}: UI_AttendanceButton의 Button이나 Popup 칸이 비어 있습니다.", this);
        }
    }

    private void Start()
    {
        // 버튼을 누르면 팝업을 연다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        // 출석 팝업을 연다.
        _popup.Open();
    }
}

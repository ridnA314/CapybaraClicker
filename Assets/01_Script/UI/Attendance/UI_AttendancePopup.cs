using UnityEngine;
using UnityEngine.UI;

// 출석 팝업을 열고 닫으며, 칸 7개에 보상과 상태를 그리는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;

    private void Awake()
    {
        // 칸이 한 회차의 칸 수만큼 연결되지 않았으면 알린다.
        if (_slots == null || _slots.Length != Attendance.SlotCount)
        {
            Debug.LogError($"{name}: UI_AttendancePopup의 Slots 칸에 칸 {Attendance.SlotCount}개를 Slot1부터 순서대로 넣어야 합니다.", this);
        }

        // 닫기 버튼이 비어 있으면 알린다.
        if (_closeButton == null)
        {
            Debug.LogError($"{name}: UI_AttendancePopup의 Close Button 칸이 비어 있습니다.", this);
            return;
        }

        // 닫기 버튼을 누르면 팝업을 닫는다.
        _closeButton.onClick.AddListener(Close);
    }

    // 팝업을 켜고 현재 값으로 다시 그린다.
    public void Open()
    {
        // 팝업을 켠다.
        gameObject.SetActive(true);

        // 현재 값으로 다시 그린다.
        Refresh();
    }

    // 팝업을 끈다.
    public void Close()
    {
        // 팝업을 끈다.
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 칸마다 보상 표의 보상을 그리고, 아직 받을 수 없으니 Wait로 둔다.
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetReward(i, AttendanceManager.Instance.GetReward(i));
            _slots[i].SetState(AttendanceSlotState.Wait);
        }
    }
}

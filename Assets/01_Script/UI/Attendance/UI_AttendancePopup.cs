using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업을 열고 닫으며, 칸 7개에 보상과 상태를 그리고 받기 버튼을 처리하는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    // 받을 수 있을 때의 문구.
    private const string ReadyMessage = "오늘 출석 보상을 받으세요.";

    // 받을 수 없을 때(받은 뒤)의 문구.
    private const string DoneMessage = "내일 다시 오세요.";

    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    // 받기 유스케이스. 팝업이 꺼진 채 시작해 Open이 Start보다 먼저 불리므로 Awake에서 만든다.
    private ClaimAttendanceUseCase _claimUseCase;

    // 필수 칸을 검사하고, 닫기·받기 버튼을 연결하고, 유스케이스를 만든다.
    private void Awake()
    {
        // 받기 유스케이스를 만든다.
        _claimUseCase = new ClaimAttendanceUseCase();

        // 칸이 한 회차의 칸 수만큼 연결되지 않았으면 알린다.
        if (_slots == null || _slots.Length != Attendance.SlotCount)
        {
            Debug.LogError($"{name}: UI_AttendancePopup의 Slots 칸에 칸 {Attendance.SlotCount}개를 Slot1부터 순서대로 넣어야 합니다.", this);
        }

        // 받기 버튼이나 문구 텍스트가 비어 있으면 알린다.
        if (_claimButton == null || _messageText == null)
        {
            Debug.LogError($"{name}: UI_AttendancePopup의 Claim Button이나 Message Text 칸이 비어 있습니다.", this);
        }
        else
        {
            // 받기 버튼을 누르면 유스케이스로 넘긴다.
            _claimButton.onClick.AddListener(OnClaimButtonClicked);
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

    private void Start()
    {
        // 출석 변경 이벤트를 구독한다.
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;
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

    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 출석이 바뀌었으니 다시 그린다.
        Refresh();
    }

    private void OnClaimButtonClicked()
    {
        // 받기를 유스케이스로 넘긴다. 다시 그리기는 변경 이벤트가 맡는다.
        _claimUseCase.Execute();
    }

    private void Refresh()
    {
        // 칸마다 보상 표의 보상과 오늘 기준 상태를 그린다.
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetReward(i, AttendanceManager.Instance.GetReward(i));
            _slots[i].SetState(AttendanceManager.Instance.GetSlotState(i));
        }

        // 받을 수 있을 때만 버튼을 켜고, 그에 맞는 문구를 적는다.
        bool canClaim = _claimUseCase.CanExecute();
        _claimButton.interactable = canClaim;
        _messageText.text = canClaim ? ReadyMessage : DoneMessage;
    }
}

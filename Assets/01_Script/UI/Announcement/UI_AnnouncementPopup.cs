using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_AnnouncementPopup : MonoBehaviour
{
    // 재시도 문구
    private const string RetryMessage = "게임을 다시 시작하세요.";

    [SerializeField] private Button _confirmButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    private void Awake()
    {
        // 문구 텍스트가 없다면 알림
        if (_messageText == null)
        {
            Debug.LogError($"{name}: UI_AnnouncementPopup의 Message Text 칸이 비어 있습니다.", this);
        }

        // 확인 버튼 없다면 알림
        if (_confirmButton == null)
        {
            Debug.LogError($"{name}: UI_AnnouncementPopup의 Confirm Button 칸이 비어 있습니다.", this);
            return;
        }

        // 확인 버튼을 누르면 팝업을 닫고 게임 종료
        _confirmButton.onClick.AddListener(ExitGame);
    }

    private void ExitGame()
    {
        Debug.Log("Exit!");
        gameObject.SetActive(false);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Open()
    {
        Debug.Log("Open!");
        gameObject.SetActive(true);
        Refresh();
    }

    private void Refresh()
    {
        _messageText.text = RetryMessage;
    }
}
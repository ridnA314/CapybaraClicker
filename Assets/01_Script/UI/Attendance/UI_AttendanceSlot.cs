using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 칸 하나에 일차·보상·상태를 그리는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private Sprite _goldSprite;
    [SerializeField] private Sprite _gemSprite;
    [SerializeField] private GameObject[] _readyObjects;
    [SerializeField] private GameObject[] _doneObjects;

    private void Awake()
    {
        // 비어 있는 필수 칸이 있으면 어느 오브젝트의 어느 칸인지 알린다.
        if (_dayText == null || _amountText == null || _coinImage == null || _goldSprite == null || _gemSprite == null)
        {
            Debug.LogError($"{name}: UI_AttendanceSlot의 Day·Amount·Coin 텍스트나 아이콘 칸이 비어 있습니다.", this);
        }
    }

    // 칸 번호(0부터)와 보상으로 "N일차", 수량, 재화 아이콘을 그린다.
    public void SetReward(int slot, Currency reward)
    {
        // 칸 번호는 0부터라 1을 더해 일차로 적는다.
        _dayText.text = $"{slot + 1}일차";

        // 수량은 큰 숫자 표기 규칙으로 적는다.
        _amountText.text = reward.ToFormattedString();

        // 재화 종류에 맞는 아이콘을 넣는다.
        _coinImage.sprite = reward.Type == CurrencyType.Gold ? _goldSprite : _gemSprite;
    }

    // 상태에 맞게 Ready·Done 표시를 켜고 끈다.
    public void SetState(AttendanceSlotState state)
    {
        // Ready일 때만 Ready 표시를 켠다.
        SetActiveAll(_readyObjects, state == AttendanceSlotState.Ready);

        // Done일 때만 Done 표시를 켠다.
        SetActiveAll(_doneObjects, state == AttendanceSlotState.Done);
    }

    private static void SetActiveAll(GameObject[] objects, bool active)
    {
        // 목록의 오브젝트를 모두 같은 상태로 맞춘다.
        foreach (GameObject target in objects)
        {
            target.SetActive(active);
        }
    }
}

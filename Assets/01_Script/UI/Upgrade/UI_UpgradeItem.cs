using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄에 레벨·이름·설명·비용을 그리는 UI 클래스.
public class UI_UpgradeItem : MonoBehaviour
{
    private const string MaxCostText = "MAX";

    [SerializeField] private UpgradeType _type;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUseCase;

    private void Start()
    {
        // 구매 유스케이스를 만든다.
        _purchaseUseCase = new PurchaseUpgradeUseCase();

        // 업그레이드 변경 이벤트를 구독한다.
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;

        // 재화 변경 이벤트를 구독한다.
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;

        // 구매 버튼 클릭을 받을 함수를 연결한다.
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 현재 상태로 한 번 그린다.
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 줄의 종류가 아니면 다시 그리지 않는다.
        if (upgrade.Type != _type)
        {
            return;
        }

        // 바뀐 업그레이드로 다시 그린다.
        Refresh(upgrade);
    }

    private void OnCurrencyChanged(Currency currency)
    {
        // 재화가 바뀌면 살 수 있는지가 달라질 수 있으니 현재 상태로 다시 그린다.
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        // 레벨을 "Lv.3" 형식으로 적는다.
        _levelText.text = $"Lv.{upgrade.Level}";

        // 이름은 기획 값의 이름을 적는다.
        _nameText.text = upgrade.Spec.DisplayName;

        // 설명 형식의 {0}에 지금 효과를 넣어 적는다.
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        // 최대 레벨이면 MAX, 아니면 비용을 줄임 형식으로 적는다.
        _costText.text = upgrade.IsMaxLevel ? MaxCostText : upgrade.Cost.ToFormattedString();

        // 살 수 있을 때만 구매 버튼을 누를 수 있게 한다.
        _buyButton.interactable = _purchaseUseCase.CanExecute(_type);
    }

    private void OnBuyButtonClicked()
    {
        // 유스케이스로 구매한다. 다시 그리기는 변경 이벤트가 맡는다.
        _purchaseUseCase.Execute(_type);
    }
}

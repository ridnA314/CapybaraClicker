using TMPro;
using UnityEngine;

public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private GameManager _gameManager;

    private void Start()
    {
        _gameManager = GameManager.Instance;
        if (_gameManager == null) return;

        _gameManager.OnCurrencyChanged += Refresh;

        // 처음 값을 바로 보여 준다
        Refresh();
    }

    private void OnDestroy()
    {
        if (_gameManager == null) return;

        _gameManager.OnCurrencyChanged -= Refresh;
    }

    private void Refresh()
    {
        if (_gameManager == null) return;

        // 골드와 젬은 큰 숫자를 단위로 줄여 적는다
        _goldText.text = _gameManager.Gold.ToFormattedString();
        _gemText.text = _gameManager.Gem.ToFormattedString();
    }
}
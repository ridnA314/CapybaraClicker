using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 게이지를 그리는 화면. Start에서 한 번 그리고 이벤트가 올 때 다시 그린다.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TMP_Text _percentText;
    [SerializeField] private GameObject _banner;
    [SerializeField] private Sprite _chargingSprite;
    [SerializeField] private Sprite _feverSprite;

    private void Start()
    {
        // FeverManager가 없으면 그리지도 구독하지도 않는다
        if (FeverManager.Instance == null)
        {
            return;
        }

        // 피버 변경 이벤트를 구독한다
        FeverManager.Instance.OnFeverChanged += Refresh;

        // 현재 상태로 한 번 그린다
        Refresh(FeverManager.Instance.Fever);
    }

    private void OnDestroy()
    {
        // 인스턴스가 이미 사라졌으면 해제할 것이 없다
        if (FeverManager.Instance == null)
        {
            return;
        }

        // 구독을 해제한다
        FeverManager.Instance.OnFeverChanged -= Refresh;
    }

    private void Refresh(IReadOnlyFever fever)
    {
        // 피버 중이면 피버용 스프라이트로, 아니면 충전용 스프라이트로 바꾼다
        _fill.sprite = fever.IsActive ? _feverSprite : _chargingSprite;

        // 피버 중에만 배너를 켠다
        _banner.SetActive(fever.IsActive);

        // 채움 비율과 퍼센트 글자를 맞춘다
        _fill.fillAmount = fever.GaugeRatio;
        _percentText.text = $"{fever.GaugePercent}%";
    }
}

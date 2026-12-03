using DG.Tweening;
using TMPro;
using UnityEngine;

// 맞은 자리에 대미지 숫자를 띄워 튀어나왔다가 위로 오르며 사라지게 하는 클래스
public class DamageFloater : MonoBehaviour
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("클릭 종류별 모양")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나오기")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _popStartRatio = 0.3f;

    [Header("떠오르기")]
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _riseDistance = 1f;

    [Header("흐려지기")]
    [SerializeField] private float _fadeStartTime = 0.4f;

    private Sequence _sequence;

    // 튀어나오기부터 흐려지기까지 연출이 끝나는 데 걸리는 시간
    public float Duration => Mathf.Max(_popDuration, _riseDuration);

    private void Awake()
    {
        // 글자 칸이 비어 있으면 알린다
        if (_damageText == null)
        {
            Debug.LogError($"{name}의 DamageFloater: Damage Text 칸이 비어 있습니다.", this);
        }
    }

    private void OnDestroy()
    {
        // 오브젝트가 먼저 사라지면 남은 연출을 끊는다
        _sequence?.Kill();
    }

    public void Show(ClickInfo clickInfo)
    {
        // 글자가 없으면 띄울 수 없다
        if (_damageText == null) return;

        // 클릭 종류에 맞는 색과 크기를 고른다
        bool isManual = clickInfo.ClickType == ClickType.Manul;
        Color color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 맞은 자리에 대미지 글자를 놓는다
        transform.position = clickInfo.HitPosition;
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;
        transform.localScale = Vector3.one * (targetScale * _popStartRatio);

        // 이미 재생 중인 연출이 있으면 끊는다
        _sequence?.Kill();

        // 튀어나오기, 떠오르기, 흐려지기를 한 시퀀스로 묶는다
        float fadeDuration = Mathf.Max(0f, _riseDuration - _fadeStartTime);
        _sequence = DOTween.Sequence();
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(transform.position.y + _riseDistance, _riseDuration));
        _sequence.Insert(_fadeStartTime, DOTween.To(() => _damageText.alpha, alpha => _damageText.alpha = alpha, 0f, fadeDuration));

        // 연출이 끝나면 오브젝트를 지운다
        _sequence.OnComplete(() => Destroy(gameObject));
    }
}

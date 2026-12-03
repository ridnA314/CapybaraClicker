using UnityEngine;

// Auto Attack by constant interval
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 간격마다 카피바라를 자동 공격한다
        HandleAutoAttack();
    }

    // 간격이 찰 때마다 카피바라를 한 번 공격한다
    private void HandleAutoAttack()
    {
        // 공격할 카피바라가 없으면 멈춘다
        if (_capybara == null) return;

        // 지난 시간을 쌓고 간격이 차지 않았으면 기다린다
        _elapsed += Time.deltaTime;
        if (_elapsed < _interval) return;

        GameManager gameManager = GameManager.Instance;
        if (gameManager == null) return;

        // 시간을 되돌린다
        _elapsed = 0f;

        // 카피바라 위치와 자동 파워로 클릭 정보를 만들어 공격한다
        ClickInfo clickInfo = new ClickInfo(gameManager.AutoPower, _capybara.transform.position, ClickType.Auto);
        _capybara.Hit(clickInfo);
    }
}

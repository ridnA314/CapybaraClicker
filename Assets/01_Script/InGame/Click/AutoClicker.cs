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

        // 시간을 되돌리고 카피바라를 공격한다
        _elapsed = 0f;
        _capybara.Hit(gameManager.AutoPower);
    }
}

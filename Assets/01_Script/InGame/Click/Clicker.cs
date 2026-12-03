using UnityEngine;
using UnityEngine.InputSystem;

//This is Clicker that attack to Capybara
public class Clicker : MonoBehaviour
{
    private Camera _camera;

    private void Start()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        // 누름을 처리해 카피바라를 공격한다
        HandleClick();
    }

    // 누름이 끝난 자리의 카피바라를 찾아 공격한다
    private void HandleClick()
    {
        if (_camera == null) return;

        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = _camera.ScreenToWorldPoint(screenPosition);

        // Detect Collider
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // Check Capybara and attack it
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            GameManager gameManager = GameManager.Instance;
            if (gameManager == null) return;

            // 누른 자리와 클릭 파워로 클릭 정보를 만들어 넘긴다
            ClickInfo clickInfo = new ClickInfo(gameManager.ClickPower, worldPosition, ClickType.Manul);
            capybara.Hit(clickInfo);
        }
    }
}
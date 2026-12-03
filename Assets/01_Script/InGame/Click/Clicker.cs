using UnityEngine;
using UnityEngine.InputSystem;

// 화면을 눌러 카피바라를 직접 때리는 클래스
public class Clicker : MonoBehaviour
{
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        HandleClick();
    }

    private void HandleClick()
    {
        // 이번 프레임에 눌렀는지 확인한다
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }

        // 누른 화면 좌표를 월드 좌표로 바꾼다
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = _camera.ScreenToWorldPoint(screenPosition);

        // 그 위치에 카피바라가 있으면 직접 클릭 정보를 만들어 때린다
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider != null && hitCollider.TryGetComponent(out Capybara capybara))
        {
            SClickInfo clickInfo = new SClickInfo(
                GameManager.Instance.ClickPower,
                worldPosition,
                EClickType.Manual);
            capybara.Hit(clickInfo);
        }
    }
}

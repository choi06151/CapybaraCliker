using UnityEngine;
using UnityEngine.InputSystem;


public class Clicker : MonoBehaviour
{
    private void Update()
    {
        HandleClick();
    }


    private void HandleClick()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }

        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        Collider2D hitCollider = Physics2D.OverlapPoint(new Vector2(worldPosition.x, worldPosition.y));
        if (hitCollider == null)
        {
            return;
        }

        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(GameManager.Instance.ClickPower);
        }
    }


}
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 화면을 눌러 카피바라를 직접 때리고, 아무것도 맞히지 못하면 빈 곳 이펙트를 띄우는 클래스
public class Clicker : MonoBehaviour
{
    // 카피바라가 아닌 빈 곳을 눌렀을 때 터뜨릴 이펙트
    [SerializeField] private GameObject _missEffectPrefab;

    // 빈 곳 이펙트가 모두 끝나는 데 걸리는 시간 (이 시간이 지나면 풀로 돌려보낸다)
    [SerializeField] private float _missEffectLifetime = 2f;

    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;

        // 이펙트 칸이 비어 있으면 알린다 (클릭 자체는 계속 동작한다)
        if (_missEffectPrefab == null)
        {
            Debug.LogError($"{name}: 빈 곳 이펙트 프리팹 칸이 비어 있어 빈 곳 클릭 이펙트를 띄우지 않습니다.", this);
        }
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
                UpgradeManager.Instance.ClickPower,
                worldPosition,
                EClickType.Manual);
            capybara.Hit(clickInfo);
            return;
        }

        // 카피바라를 맞히지 못했으면 빈 곳 이펙트를 띄운다
        PlayMissEffect(worldPosition);
    }

    private void PlayMissEffect(Vector2 worldPosition)
    {
        // 이펙트가 없거나 UI(버튼 등) 위를 눌렀으면 띄우지 않는다
        if (_missEffectPrefab == null)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // 눌린 위치에 팩토리에서 받은 이펙트를 띄운다
        FeedBackFactory.CreateEffect(_missEffectPrefab, worldPosition, 1f, _missEffectLifetime);
    }
}

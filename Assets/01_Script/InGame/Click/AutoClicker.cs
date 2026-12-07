using UnityEngine;

// 일정 간격마다 카피바라를 자동으로 때리는 클래스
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
        HandleAutoClick();
    }

    private void HandleAutoClick()
    {
        if (_capybara == null)
        {
            return;
        }

        // 시간을 쌓고 간격이 지나지 않았으면 기다린다
        _elapsed += Time.deltaTime;
        if (_elapsed < _interval)
        {
            return;
        }

        // 자동 클릭 정보를 만들어 카피바라를 때린다
        _elapsed = 0f;
        SClickInfo clickInfo = new SClickInfo(
            UpgradeManager.Instance.AutoPower,
            _capybara.transform.position,
            EClickType.Auto);
        _capybara.Hit(clickInfo);
    }
}

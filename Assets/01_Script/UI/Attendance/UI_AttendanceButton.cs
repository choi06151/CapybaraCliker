using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼으로 팝업을 열고, 오늘 받을 보상이 있으면 빨간 점을 보이는 UI
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _redDot;
    [SerializeField] private UI_AttendancePopup _popup;

    private int _shownToday;

    private void Start()
    {
        // 매니저의 Awake가 끝난 뒤인 Start에서 구독한다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        _button.onClick.AddListener(OnButtonClicked);

        // 처음 값을 한 번 표시한다
        Refresh();
    }

    private void Update()
    {
        // 자정이 지나 날짜가 바뀌었을 때만 빨간 점을 다시 맞춘다
        if (AttendanceManager.Instance.Today != _shownToday)
        {
            Refresh();
        }
    }

    private void OnDestroy()
    {
        // 버튼 구독을 해제한다
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }

        // 매니저가 먼저 사라졌을 수 있으므로 확인한 뒤 구독을 해제한다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void OnButtonClicked()
    {
        // 출석 팝업을 연다
        _popup.Open();
    }

    private void Refresh()
    {
        // 오늘 날짜를 기억하고, 받을 수 있을 때만 빨간 점을 보인다
        _shownToday = AttendanceManager.Instance.Today;
        _redDot.SetActive(AttendanceManager.Instance.CanClaim);
    }
}

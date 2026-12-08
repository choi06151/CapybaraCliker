using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 7일 출석 칸과 보상 받기·닫기 버튼을 보여 주는 출석 팝업 UI
public class UI_AttendancePopup : MonoBehaviour
{
    private const string ReadyMessage = "오늘 출석 보상을 받으세요.";
    private const string DoneMessage = "오늘 출석 보상을 이미 받았습니다. 내일 다시 오세요.";

    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _messageText;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    private void Awake()
    {
        // 처음에는 꺼져 있어도 버튼 입력은 한 번만 연결한다
        _claimButton.onClick.AddListener(OnClaimClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        // 열릴 때마다 오늘 날짜 기준으로 칸을 새로 보이고, 기록이 바뀌면 다시 보이도록 구독한다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        // 매니저가 먼저 사라졌을 수 있으므로 확인한 뒤 구독을 해제한다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void OnDestroy()
    {
        // 버튼 구독을 해제한다
        _claimButton.onClick.RemoveListener(OnClaimClicked);
        _closeButton.onClick.RemoveListener(Close);
    }

    public void Open()
    {
        // 팝업을 연다
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 팝업을 닫는다
        gameObject.SetActive(false);
    }

    private void OnClaimClicked()
    {
        // 받을 수 있는지 확인하고 출석을 기록한 뒤 보상을 받는다 (실패하면 아무 일도 없다)
        if (_claimUseCase.Execute())
        {
            _messageText.text = $"{AttendanceManager.Instance.Record.LastClaimedDay}일차 보상을 받았습니다!";
            return;
        }

        // 못 받았으면 날짜가 바뀌었을 수 있으니 화면을 다시 맞춘다
        Refresh();
    }

    private void Refresh()
    {
        AttendanceManager manager = AttendanceManager.Instance;
        int today = manager.Today;

        // 칸마다 차수, 보상, 상태를 보인다
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            _slots[i].Show(day, manager.GetReward(day), manager.Record.GetSlotState(day, today));
        }

        // 오늘 받을 수 있을 때만 받기 버튼을 켜고 안내 글을 맞춘다
        bool canClaim = manager.CanClaim;
        _claimButton.interactable = canClaim;
        if (canClaim)
        {
            _messageText.text = ReadyMessage;
        }
        else if (manager.Record.LastClaimedDate == today)
        {
            _messageText.text = DoneMessage;
        }
    }
}

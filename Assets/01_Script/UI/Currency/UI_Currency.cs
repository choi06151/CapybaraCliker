using TMPro;
using UnityEngine;

// 골드와 젬이 바뀔 때만 텍스트를 갱신하는 재화 표시 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // CurrencyManager의 Awake가 끝난 뒤인 Start에서 구독한다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 처음 값을 한 번 표시한다
        Refresh();
    }

    private void OnDestroy()
    {
        // CurrencyManager가 먼저 사라졌을 수 있으므로 확인한 뒤 구독을 해제한다
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
    }

    private void Refresh()
    {
        // 골드와 젬 텍스트를 현재 잔액으로 바꾼다
        _goldText.text = CurrencyManager.Instance.Get(CurrencyType.Gold).ToFormattedString();
        _gemText.text = CurrencyManager.Instance.Get(CurrencyType.Gem).ToFormattedString();
    }
}

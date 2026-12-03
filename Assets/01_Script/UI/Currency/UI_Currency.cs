using TMPro;
using UnityEngine;

// 골드와 젬이 바뀔 때만 텍스트를 갱신하는 재화 표시 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // GameManager의 Awake가 끝난 뒤인 Start에서 구독한다
        GameManager.Instance.OnGoldChanged += RefreshGold;
        GameManager.Instance.OnGemChanged += RefreshGem;

        // 처음 값을 한 번 표시한다
        RefreshGold(GameManager.Instance.Gold);
        RefreshGem(GameManager.Instance.Gem);
    }

    private void OnDestroy()
    {
        // GameManager가 먼저 사라졌을 수 있으므로 확인한 뒤 구독을 해제한다
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.OnGoldChanged -= RefreshGold;
        GameManager.Instance.OnGemChanged -= RefreshGem;
    }

    private void RefreshGold(double gold)
    {
        _goldText.text = gold.ToFormattedString();
    }

    private void RefreshGem(double gem)
    {
        _gemText.text = gem.ToFormattedString();
    }
}

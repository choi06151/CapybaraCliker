using TMPro;
using UnityEngine;

// 출석 칸 하나의 차수, 보상, 받을 수 있음·받음 표시를 보여 주는 UI
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _check;

    public void Show(int day, Currency reward, AttendanceSlotState state)
    {
        // 차수와 보상 이름, 금액을 적는다
        _dayText.text = $"{day}일차\n+{reward.ToFormattedString()} {GetCurrencyName(reward.Type)}";
        _amountText.text = reward.ToFormattedString();

        // 받을 수 있는 칸은 강조하고, 받은 칸은 체크를 보인다
        _highlight.SetActive(state == AttendanceSlotState.Claimable);
        _check.SetActive(state == AttendanceSlotState.Claimed);
    }

    private static string GetCurrencyName(CurrencyType type)
    {
        // 재화 종류에 맞는 이름을 고른다
        return type == CurrencyType.Gem ? "젬" : "골드";
    }
}

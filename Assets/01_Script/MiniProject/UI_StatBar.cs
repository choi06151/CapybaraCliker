using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 스탯 이름, 수치, 채워지는 막대를 보여 주는 한 줄 클래스
public class UI_StatBar : MonoBehaviour
{
    private const float FillDuration = 0.5f;

    [SerializeField] private TMP_Text _labelText;
    [SerializeField] private TMP_Text _valueText;
    [SerializeField] private Image _fill;

    public void Set(string label, float value, float max)
    {
        // 1. 이름과 수치 글자를 채운다
        _labelText.text = label;
        _valueText.text = value.ToString("0.#");

        // 2. 막대를 0에서 수치 비율까지 차오르게 한다
        _fill.fillAmount = 0f;
        _fill.DOFillAmount(Mathf.Clamp01(value / max), FillDuration);
    }
}

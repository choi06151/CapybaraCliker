using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

// 업그레이드 한 줄의 레벨, 이름, 설명, 비용을 보여 주고 구매 버튼을 처리하는 UI
public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _upgradeType;
    [SerializeField] private TextMeshProUGUI _levelText;
    [FormerlySerializedAs("_NameText")]
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [FormerlySerializedAs("_buyBotton")]
    [SerializeField] private Button _buyButton;

    private readonly PurchaseUpgradeUseCase _purchaseUseCase = new PurchaseUpgradeUseCase();

    private void Start()
    {
        // 매니저의 Awake가 끝난 뒤인 Start에서 구독한다
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        _buyButton.onClick.AddListener(OnBuyClicked);

        // 처음 값을 한 번 표시한다
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼 구독을 해제한다
        if (_buyButton != null)
        {
            _buyButton.onClick.RemoveListener(OnBuyClicked);
        }

        // 매니저가 먼저 사라졌을 수 있으므로 확인한 뒤 구독을 해제한다
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 내 종류의 업그레이드가 바뀐 경우에만 갱신한다
        if (upgrade.Type == _upgradeType)
        {
            Refresh();
        }
    }

    private void OnBuyClicked()
    {
        // 살 수 있는지 확인하고 비용을 낸 뒤 레벨을 올린다 (실패하면 아무 일도 없다)
        _purchaseUseCase.Execute(_upgradeType);
    }

    private void Refresh()
    {
        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(_upgradeType);

        // 이름과 설명(레벨당 효과를 끼워 넣는다)을 적는다
        _nameText.text = upgrade.Spec.Name;
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Spec.EffectPerLevel.ToFormattedString());

        // 최대 레벨이면 MAX를 보이고 버튼을 막는다
        if (upgrade.IsMaxLevel)
        {
            _levelText.text = "Lv.MAX";
            _costText.text = "MAX";
            _buyButton.interactable = false;
            return;
        }

        // 레벨과 비용을 적고, 살 수 있을 때만 버튼을 켠다
        _levelText.text = $"Lv.{upgrade.Level}";
        _costText.text = upgrade.Cost.ToFormattedString();
        _buyButton.interactable = _purchaseUseCase.CanExecute(_upgradeType);
    }
}

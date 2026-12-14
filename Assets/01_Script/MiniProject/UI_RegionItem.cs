using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 지역 하나를 아이콘, 이름, 챔피언 수로 보여 주는 버튼 클래스
public class UI_RegionItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private RawImage _icon;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _countText;

    public async void Setup(RegionSummaryDto region, Action<string> onClick)
    {
        // 1. 이름과 챔피언 수를 채우고 누르면 지역 slug를 넘긴다
        _nameText.text = region.name;
        _countText.text = $"챔피언 {region.count}명";
        _button.onClick.AddListener(() => onClick(region.slug));

        // 2. 아이콘 이미지를 받아 넣는다
        await ImageLoader.LoadAsync(_icon, region.image);
    }
}

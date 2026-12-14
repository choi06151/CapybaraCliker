using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 챔피언 하나를 아이콘과 이름으로 보여 주는 버튼 클래스
public class UI_ChampionItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private RawImage _icon;
    [SerializeField] private TMP_Text _nameText;

    public async void Setup(ChampionSummaryDto champion, Action<string> onClick)
    {
        // 1. 이름을 채우고 누르면 챔피언 id를 넘긴다
        _nameText.text = champion.name;
        _button.onClick.AddListener(() => onClick(champion.id));

        // 2. 아이콘 이미지를 받아 넣는다
        await ImageLoader.LoadAsync(_icon, champion.icon);
    }
}

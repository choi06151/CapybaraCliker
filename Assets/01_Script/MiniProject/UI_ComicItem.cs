using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 코믹 하나를 표지와 제목으로 보여 주는 버튼 클래스
public class UI_ComicItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private RawImage _cover;
    [SerializeField] private TMP_Text _titleText;

    public async void Setup(ComicSummaryDto comic, Action<string> onClick)
    {
        // 1. 제목을 채우고 누르면 코믹 id를 넘긴다
        _titleText.text = comic.title;
        _button.onClick.AddListener(() => onClick(comic.id));

        // 2. 표지 이미지를 받아 넣는다
        await ImageLoader.LoadAsync(_cover, comic.cover);
    }
}

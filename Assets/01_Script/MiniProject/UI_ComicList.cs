using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 코믹 표지를 격자로 보여 주고 누르면 코믹 뷰어로 가는 화면 클래스
public class UI_ComicList : MonoBehaviour
{
    [SerializeField] private Button _backButton;
    [SerializeField] private TMP_Text _statusText;
    [SerializeField] private Transform _content;
    [SerializeField] private UI_ComicItem _itemPrefab;

    private UI_Encyclopedia _encyclopedia;
    private bool _loaded;

    public void Init(UI_Encyclopedia encyclopedia)
    {
        // 1. 중심 클래스를 기억하고 뒤로가기는 지역 목록으로 연결한다
        _encyclopedia = encyclopedia;
        _backButton.onClick.AddListener(_encyclopedia.ShowRegions);
    }

    public async void Show()
    {
        // 1. 이미 채워져 있으면 다시 받지 않는다
        if (_loaded)
        {
            return;
        }

        // 2. 서버에서 코믹 목록을 받는다
        _statusText.text = "불러오는 중...";
        ComicListDto list = await ApiClient.GetAsync<ComicListDto>("/comics");
        if (this == null)
        {
            return;
        }

        if (list == null)
        {
            _statusText.text = "코믹을 불러오지 못했습니다";
            return;
        }

        // 3. 코믹마다 표지 버튼을 만들어 눌렀을 때 뷰어로 가게 한다
        _statusText.text = "";
        foreach (ComicSummaryDto comic in list.comics)
        {
            UI_ComicItem item = Instantiate(_itemPrefab, _content);
            item.Setup(comic, _encyclopedia.ShowComic);
        }

        _loaded = true;
    }
}

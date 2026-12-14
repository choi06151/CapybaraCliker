using UnityEngine;
using UnityEngine.UI;

// 지역(챕터) 아이콘을 격자로 보여 주고 누르면 그 지역으로 들어가는 첫 화면 클래스
public class UI_RegionList : MonoBehaviour
{
    [SerializeField] private Button _comicButton;
    [SerializeField] private Transform _content;
    [SerializeField] private UI_RegionItem _itemPrefab;

    private UI_Encyclopedia _encyclopedia;
    private bool _loaded;

    public void Init(UI_Encyclopedia encyclopedia)
    {
        // 1. 화면 전환을 부탁할 중심 클래스를 기억한다
        _encyclopedia = encyclopedia;

        // 2. 코믹 버튼을 누르면 코믹 목록으로 간다
        _comicButton.onClick.AddListener(_encyclopedia.ShowComics);
    }

    public async void Show()
    {
        // 1. 이미 채워져 있으면 다시 받지 않는다
        if (_loaded)
        {
            return;
        }

        // 2. 서버에서 지역 목록을 받는다
        RegionListDto list = await ApiClient.GetAsync<RegionListDto>("/regions");
        if (list == null || this == null)
        {
            return;
        }

        // 3. 지역마다 아이콘 버튼을 만들어 눌렀을 때 그 지역으로 가게 한다
        foreach (RegionSummaryDto region in list.regions)
        {
            UI_RegionItem item = Instantiate(_itemPrefab, _content);
            item.Setup(region, _encyclopedia.ShowRegion);
        }

        _loaded = true;
    }
}

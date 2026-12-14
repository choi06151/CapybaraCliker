using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 한 지역의 설명과 소속 챔피언 아이콘을 보여 주고 누르면 챔피언 상세로 가는 챕터 화면 클래스
public class UI_RegionDetail : MonoBehaviour
{
    [SerializeField] private Button _backButton;
    [SerializeField] private RawImage _headerImage;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private Transform _content;
    [SerializeField] private UI_ChampionItem _itemPrefab;

    private UI_Encyclopedia _encyclopedia;

    public void Init(UI_Encyclopedia encyclopedia)
    {
        // 1. 중심 클래스를 기억하고 뒤로가기는 지역 목록으로 연결한다
        _encyclopedia = encyclopedia;
        _backButton.onClick.AddListener(_encyclopedia.ShowRegions);
    }

    public async void Show(string slug)
    {
        // 1. 이전 지역의 챔피언 아이콘을 모두 지우고 화면을 비운다
        foreach (Transform child in _content)
        {
            Destroy(child.gameObject);
        }

        _nameText.text = "";
        _descriptionText.text = "";
        _headerImage.color = new Color(1f, 1f, 1f, 0f);

        // 2. 서버에서 지역 정보를 받는다
        RegionDetailDto region = await ApiClient.GetAsync<RegionDetailDto>($"/regions/{slug}");
        if (region == null || this == null)
        {
            return;
        }

        // 3. 이름과 설명을 채운다
        _nameText.text = region.name;
        _descriptionText.text = region.description;

        // 4. 소속 챔피언마다 아이콘 버튼을 만들어 눌렀을 때 상세로 가게 한다
        foreach (ChampionSummaryDto champion in region.champions)
        {
            UI_ChampionItem item = Instantiate(_itemPrefab, _content);
            item.Setup(champion, _encyclopedia.ShowChampion);
        }

        // 5. 지역 대표 이미지를 받아 넣는다
        await ImageLoader.LoadAsync(_headerImage, region.image);
    }
}

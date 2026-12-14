using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 챔피언의 기본 스탯과 스토리를 보여 주는 상세 화면 클래스
public class UI_ChampionDetail : MonoBehaviour
{
    [SerializeField] private Button _backButton;
    [SerializeField] private RawImage _portraitImage;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _regionText;
    [SerializeField] private UI_StatBar[] _statBars;
    [SerializeField] private TMP_Text _quoteText;
    [SerializeField] private TMP_Text _shortBioText;
    [SerializeField] private TMP_Text _fullBioText;

    private UI_Encyclopedia _encyclopedia;
    private string _regionSlug;

    public void Init(UI_Encyclopedia encyclopedia)
    {
        // 1. 중심 클래스를 기억하고 뒤로가기는 소속 지역으로 연결한다
        _encyclopedia = encyclopedia;
        _backButton.onClick.AddListener(() => _encyclopedia.ShowRegion(_regionSlug));
    }

    public async void Show(string championId)
    {
        // 1. 이전 챔피언의 내용을 비운다
        _nameText.text = "";
        _titleText.text = "";
        _regionText.text = "";
        _quoteText.text = "";
        _shortBioText.text = "";
        _fullBioText.text = "";
        _portraitImage.color = new Color(1f, 1f, 1f, 0f);

        // 2. 서버에서 챔피언 정보를 받는다
        ChampionDetailDto champion = await ApiClient.GetAsync<ChampionDetailDto>($"/champion/{championId}");
        if (champion == null || this == null)
        {
            return;
        }

        // 3. 이름, 칭호, 출생 지역을 채운다
        _regionSlug = champion.region_slug;
        _nameText.text = champion.name;
        _titleText.text = champion.title;
        _regionText.text = champion.races.Length > 0 ? $"{champion.region} · {string.Join(", ", champion.races)}" : champion.region;

        // 4. 기본 스탯 막대를 채운다
        _statBars[0].Set("체력", champion.stats.hp, 1000f);
        _statBars[1].Set("마나", champion.stats.mp, 600f);
        _statBars[2].Set("이동 속도", champion.stats.movespeed, 400f);
        _statBars[3].Set("방어력", champion.stats.armor, 60f);
        _statBars[4].Set("마법 저항력", champion.stats.spellblock, 50f);
        _statBars[5].Set("사거리", champion.stats.attackrange, 650f);
        _statBars[6].Set("공격력", champion.stats.attackdamage, 80f);
        _statBars[7].Set("난이도", champion.info.difficulty, 10f);

        // 5. 스토리 글을 채운다
        _quoteText.text = string.IsNullOrEmpty(champion.quote) ? "" : $"{champion.quote}\n- {champion.quote_author}";
        _shortBioText.text = champion.short_bio;
        _fullBioText.text = champion.full_bio;

        // 6. 초상화 이미지를 받아 넣는다
        await ImageLoader.LoadAsync(_portraitImage, champion.portrait);
    }
}

using DG.Tweening;
using UnityEngine;

// 지역 목록, 지역 챕터, 챔피언 상세, 코믹 목록, 코믹 뷰어 화면을 전환하는 백과사전의 중심 클래스
public class UI_Encyclopedia : MonoBehaviour
{
    private const float FadeDuration = 0.25f;

    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";
    [SerializeField] private UI_RegionList _regionList;
    [SerializeField] private UI_RegionDetail _regionDetail;
    [SerializeField] private UI_ChampionDetail _championDetail;
    [SerializeField] private UI_ComicList _comicList;
    [SerializeField] private UI_ComicViewer _comicViewer;

    private void Start()
    {
        // 1. 서버 주소를 정하고 각 화면에 중심 클래스를 알려 준다
        ApiClient.BaseUrl = _baseUrl;
        _regionList.Init(this);
        _regionDetail.Init(this);
        _championDetail.Init(this);
        _comicList.Init(this);
        _comicViewer.Init(this);

        // 2. 처음에는 지역 목록 화면을 보여 준다
        ShowRegions();
    }

    public void ShowRegions()
    {
        // 지역 목록 화면만 켜고 내용을 채운다
        SwitchScreen(_regionList.gameObject);
        _regionList.Show();
    }

    public void ShowRegion(string slug)
    {
        // 지역 챕터 화면만 켜고 그 지역의 챔피언을 채운다
        SwitchScreen(_regionDetail.gameObject);
        _regionDetail.Show(slug);
    }

    public void ShowChampion(string championId)
    {
        // 챔피언 상세 화면만 켜고 정보를 채운다
        SwitchScreen(_championDetail.gameObject);
        _championDetail.Show(championId);
    }

    public void ShowComics()
    {
        // 코믹 목록 화면만 켜고 표지를 채운다
        SwitchScreen(_comicList.gameObject);
        _comicList.Show();
    }

    public void ShowComic(string comicId)
    {
        // 코믹 뷰어 화면만 켜고 코믹을 불러온다
        SwitchScreen(_comicViewer.gameObject);
        _comicViewer.Show(comicId);
    }

    private void SwitchScreen(GameObject target)
    {
        // 1. 모든 화면 중 대상만 켜고 나머지는 끈다
        _regionList.gameObject.SetActive(_regionList.gameObject == target);
        _regionDetail.gameObject.SetActive(_regionDetail.gameObject == target);
        _championDetail.gameObject.SetActive(_championDetail.gameObject == target);
        _comicList.gameObject.SetActive(_comicList.gameObject == target);
        _comicViewer.gameObject.SetActive(_comicViewer.gameObject == target);

        // 2. 켜진 화면은 서서히 나타나게 한다
        CanvasGroup group = target.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = 0f;
            group.DOFade(1f, FadeDuration);
        }
    }
}

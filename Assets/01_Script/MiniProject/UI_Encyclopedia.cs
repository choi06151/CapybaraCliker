using DG.Tweening;
using UnityEngine;

// 지역 목록, 지역 챕터, 챔피언 상세 세 화면을 전환하는 백과사전의 중심 클래스
public class UI_Encyclopedia : MonoBehaviour
{
    private const float FadeDuration = 0.25f;

    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";
    [SerializeField] private UI_RegionList _regionList;
    [SerializeField] private UI_RegionDetail _regionDetail;
    [SerializeField] private UI_ChampionDetail _championDetail;

    private void Start()
    {
        // 1. 서버 주소를 정하고 각 화면에 중심 클래스를 알려 준다
        ApiClient.BaseUrl = _baseUrl;
        _regionList.Init(this);
        _regionDetail.Init(this);
        _championDetail.Init(this);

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

    private void SwitchScreen(GameObject target)
    {
        // 1. 세 화면 중 대상만 켜고 나머지는 끈다
        _regionList.gameObject.SetActive(_regionList.gameObject == target);
        _regionDetail.gameObject.SetActive(_regionDetail.gameObject == target);
        _championDetail.gameObject.SetActive(_championDetail.gameObject == target);

        // 2. 켜진 화면은 서서히 나타나게 한다
        CanvasGroup group = target.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = 0f;
            group.DOFade(1f, FadeDuration);
        }
    }
}

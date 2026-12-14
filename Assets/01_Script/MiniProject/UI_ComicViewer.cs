using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 코믹을 세로로 스크롤하며 읽는 뷰어 클래스 (끝에 가까워지면 다음 조각을 이어서 불러온다)
public class UI_ComicViewer : MonoBehaviour
{
    private const int BatchSize = 3;
    private const float LoadMargin = 2500f;

    [SerializeField] private Button _backButton;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _statusText;
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private Transform _content;
    [SerializeField] private UI_ComicPage _pagePrefab;

    private UI_Encyclopedia _encyclopedia;
    private ComicChunkDto[] _chunks;
    private int _nextIndex;

    public void Init(UI_Encyclopedia encyclopedia)
    {
        // 1. 중심 클래스를 기억하고 뒤로가기는 코믹 목록으로 연결한다
        _encyclopedia = encyclopedia;
        _backButton.onClick.AddListener(_encyclopedia.ShowComics);

        // 2. 스크롤할 때마다 다음 조각을 불러올 때인지 확인한다
        _scrollRect.onValueChanged.AddListener(_ => LoadMoreIfNeeded());
    }

    public async void Show(string comicId)
    {
        // 1. 이전에 보던 코믹을 지우고 화면을 비운다
        foreach (Transform child in _content)
        {
            Destroy(child.gameObject);
        }

        _chunks = null;
        _nextIndex = 0;
        _titleText.text = "";
        _statusText.text = "불러오는 중...";

        // 2. 서버에서 코믹의 조각 목록을 받는다
        ComicDetailDto comic = await ApiClient.GetAsync<ComicDetailDto>($"/comics/{comicId}");
        if (this == null)
        {
            return;
        }

        if (comic == null)
        {
            _statusText.text = "코믹을 불러오지 못했습니다";
            return;
        }

        // 3. 제목을 채우고 맨 위부터 처음 몇 조각을 불러온다
        _titleText.text = comic.title;
        _statusText.text = "";
        _chunks = comic.chunks;
        _scrollRect.verticalNormalizedPosition = 1f;
        LoadMore();
    }

    private void LoadMoreIfNeeded()
    {
        // 1. 아직 불러올 조각이 없으면 끝낸다
        if (_chunks == null || _nextIndex >= _chunks.Length)
        {
            return;
        }

        // 2. 화면 아래로 남은 길이가 적으면 다음 조각을 불러온다
        RectTransform content = _scrollRect.content;
        float remaining = content.rect.height - _scrollRect.viewport.rect.height - content.anchoredPosition.y;
        if (remaining < LoadMargin)
        {
            LoadMore();
        }
    }

    private void LoadMore()
    {
        // 1. 다음 조각 몇 개의 자리를 만들고 이미지를 받게 한다
        float displayWidth = _scrollRect.viewport.rect.width;
        int end = Mathf.Min(_nextIndex + BatchSize, _chunks.Length);
        for (; _nextIndex < end; _nextIndex++)
        {
            UI_ComicPage page = Instantiate(_pagePrefab, _content);
            page.Setup(_chunks[_nextIndex], displayWidth);
        }

        // 2. 늘어난 길이를 바로 계산해 둔다
        LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.content);
    }
}

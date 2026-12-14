using UnityEngine;
using UnityEngine.UI;

// 코믹 이미지 한 조각을 보여 주고 사라질 때 이미지 메모리를 돌려주는 클래스
public class UI_ComicPage : MonoBehaviour
{
    [SerializeField] private RawImage _image;
    [SerializeField] private LayoutElement _layout;

    public async void Setup(ComicChunkDto chunk, float displayWidth)
    {
        // 1. 이미지가 오기 전에 자리부터 잡아 스크롤 길이가 흔들리지 않게 한다
        _layout.preferredHeight = chunk.height * displayWidth / chunk.width;

        // 2. 서버가 잘라 준 조각을 받아 넣는다 (기억해 두지 않는다)
        await ImageLoader.LoadAsync(_image, ApiClient.BaseUrl + chunk.path, false);
    }

    private void OnDestroy()
    {
        // 받아 둔 이미지를 메모리에서 지운다
        if (_image != null && _image.texture != null)
        {
            Destroy(_image.texture);
        }
    }
}

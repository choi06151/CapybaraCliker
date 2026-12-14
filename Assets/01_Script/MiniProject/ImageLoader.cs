using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 주소의 이미지를 받아 RawImage에 넣고, 한 번 받은 이미지는 기억해 두는 도우미 클래스
public static class ImageLoader
{
    private const float FadeDuration = 0.25f;

    private static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

    public static async Task LoadAsync(RawImage target, string url, bool useCache = true)
    {
        // 1. 주소가 비어 있으면 아무것도 하지 않는다
        if (string.IsNullOrEmpty(url))
        {
            return;
        }

        // 2. 이미 받은 이미지면 바로 넣는다
        if (useCache && Cache.TryGetValue(url, out Texture2D cached) && cached != null)
        {
            target.texture = cached;
            target.color = Color.white;
            return;
        }

        // 3. 이미지를 받는 동안은 투명하게 둔다
        target.color = new Color(1f, 1f, 1f, 0f);
        using UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        await request.SendWebRequest();

        // 4. 기다리는 사이 화면이 사라졌거나 실패했으면 끝낸다
        if (target == null || request.result != UnityWebRequest.Result.Success)
        {
            return;
        }

        // 5. 이미지를 기억해 두고 부드럽게 나타나게 한다
        Texture2D texture = DownloadHandlerTexture.GetContent(request);
        if (useCache)
        {
            Cache[url] = texture;
        }

        target.texture = texture;
        target.DOFade(1f, FadeDuration);
    }
}

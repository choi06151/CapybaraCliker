using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 서버에 GET 요청을 보내 응답 JSON을 데이터 클래스로 바꿔 돌려주는 도우미 클래스
public static class ApiClient
{
    public static string BaseUrl { get; set; } = "http://127.0.0.1:8000";

    public static async Task<T> GetAsync<T>(string path) where T : class
    {
        // 1. 서버 주소와 경로를 합쳐 요청을 보내고 응답을 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(BaseUrl + path);
        await request.SendWebRequest();

        // 2. 실패하면 이유를 남기고 null을 돌려준다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"요청 실패: {path} / {request.result} / {request.error}");
            return null;
        }

        // 3. 성공하면 JSON을 데이터 클래스로 바꿔 돌려준다
        return JsonUtility.FromJson<T>(request.downloadHandler.text);
    }
}


using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class TextRequestTest : MonoBehaviour
{

    private void Start()
    {
        StartCoroutine(GetText());
    }
    private IEnumerator GetText()
    {
        // http(hyper text transfer protocol) 웹서버는
        // 요청을 보내면
        // 응답을 주는 구조

        string url = "http://www.google.com";

        // 주소를 보낼 요청 객체를 만든다
        UnityWebRequest requset = UnityWebRequest.Get(url);

        yield return requset.SendWebRequest();


        if (requset.isNetworkError || requset.isHttpError)
        {
            Debug.Log(requset.error);
        }
        Debug.Log(requset.downloadHandler.text);
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 이메일과 비밀번호를 입력받고 로그인 버튼 입력을 받는 로그인 화면 UI
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private void Start()
    {
        // 안내 글을 비워 둔다
        _messageText.text = string.Empty;

        // 로그인 버튼 입력을 받는다
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 로그인 버튼 구독을 해제한다
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnLoginButtonClicked()
    {
        // 로그인 버튼을 눌렀을 때 하는 일은 나중에 만든다
    }
}

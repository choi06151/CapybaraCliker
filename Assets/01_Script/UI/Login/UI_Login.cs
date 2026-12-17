using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 이메일과 비밀번호를 입력받아 로그인하고, 성공하면 로딩 화면을 보이며 GameScene을 여는 로그인 화면 UI
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // 비동기 불러오기는 활성화를 막으면 진행률이 0.9에서 멈추므로 0.9를 100%로 본다
    private const float LoadReadyProgress = 0.9f;

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private bool _isLoading;

    private void Start()
    {
        // 안내 글을 비운다
        _messageText.text = string.Empty;

        // 로그인 버튼 입력을 받는다
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 로그인 버튼 구독을 해제한다
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private async void OnLoginButtonClicked()
    {
        // 이미 불러오는 중이면 두 번 불러오지 않도록 무시한다
        if (_isLoading)
        {
            return;
        }

        // 입력한 값으로 계정을 만든다 (이메일·비밀번호 꼴이 틀리면 만들 수 없다)
        Account account;
        try
        {
            account = new Account(_emailInput.text, _passwordInput.text);
        }
        catch (ArgumentException exception)
        {
            _messageText.text = exception.Message;
            return;
        }

        // 서버 응답을 기다리는 동안 버튼을 또 눌러도 무시한다
        _isLoading = true;
        _messageText.text = "로그인 중...";

        // 서버에 로그인을 요청하고, 실패하면 까닭을 안내 글로 보인다
        AuthResult result = await AccountManager.Instance.TryLogInAsync(account);
        if (!result.IsSuccess)
        {
            _isLoading = false;
            _messageText.text = GetFailMessage(result.FailReason.Value);
            return;
        }

        // 로그인에 성공하면 서버에서 내 플레이어 데이터를 불러온다
        _messageText.text = "데이터 불러오는 중...";
        try
        {
            await PlayerDataManager.Instance.LoadAsync();
        }
        catch (Exception exception)
        {
            // 불러오지 못하면 게임을 시작하지 않고 다시 시도할 수 있게 한다
            Debug.LogError(exception.Message);
            _isLoading = false;
            _messageText.text = "데이터를 불러오지 못했습니다. 다시 시도해 주세요.";
            return;
        }

        // 성공하면 로딩 화면을 보이며 GameScene을 연다
        StartCoroutine(LoadGameScene());
    }

    private IEnumerator LoadGameScene()
    {
        // 로그인 화면을 끄고 로딩 화면을 켠다
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        ShowProgress(0f);

        // GameScene을 비동기로 불러오되, 다 불러오기 전에는 넘어가지 않게 막는다
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);
        operation.allowSceneActivation = false;

        // 불러오는 동안 진행률을 보인다
        while (operation.progress < LoadReadyProgress)
        {
            ShowProgress(operation.progress / LoadReadyProgress);
            yield return null;
        }

        // 100%를 보인 뒤 장면을 넘긴다
        ShowProgress(1f);
        operation.allowSceneActivation = true;
    }

    private void ShowProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자로 진행률을 보인다
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private static string GetFailMessage(AuthFailReason reason)
    {
        // 실패한 까닭에 맞는 안내 글을 고른다
        switch (reason)
        {
            case AuthFailReason.AccountNotFound:
                return "이메일 또는 비밀번호가 올바르지 않습니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            case AuthFailReason.ServerError:
                return "서버에 연결할 수 없습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}

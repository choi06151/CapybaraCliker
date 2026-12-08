using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 이메일과 비밀번호를 입력받아 로그인·회원가입을 하고, 로그인에 성공하면 로딩 화면을 보이며 GameScene을 여는 로그인 화면 UI
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // 비동기 불러오기는 활성화를 막으면 진행률이 0.9에서 멈추므로 0.9를 100%로 본다
    private const float LoadReadyProgress = 0.9f;

    private const string LogInLabel = "로그인";
    private const string SignUpLabel = "회원가입";
    private const string ToSignUpLink = "계정이 없으신가요? <color=#FFAE00><u>회원가입</u></color>";
    private const string ToLogInLink = "이미 계정이 있으신가요? <color=#FFAE00><u>로그인</u></color>";

    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private GameObject _confirmGroup;
    [SerializeField] private TMP_InputField _confirmInput;
    [SerializeField] private TextMeshProUGUI _matchMessageText;
    [SerializeField] private Button _modeButton;
    [SerializeField] private TextMeshProUGUI _modeLinkText;

    private readonly EmailSpecification _emailSpecification = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpecification = new PasswordSpecification();

    private bool _isLoading;
    private bool _isSignUpMode;
    private TextMeshProUGUI _loginButtonLabel;

    private void Start()
    {
        // 버튼 안의 글자를 찾아 둔다
        _loginButtonLabel = _loginButton.GetComponentInChildren<TextMeshProUGUI>();

        // 처음에는 로그인 모드로 보인다
        SetMode(false);

        // 버튼 입력과 입력 칸의 변화를 받는다
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _modeButton.onClick.AddListener(OnModeButtonClicked);
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);
        _confirmInput.onValueChanged.AddListener(OnInputChanged);
    }

    private void OnDestroy()
    {
        // 구독을 모두 해제한다
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        _modeButton.onClick.RemoveListener(OnModeButtonClicked);
        _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
        _confirmInput.onValueChanged.RemoveListener(OnInputChanged);
    }

    private void OnModeButtonClicked()
    {
        // 불러오는 중에는 모드를 바꾸지 않는다
        if (_isLoading)
        {
            return;
        }

        // 로그인과 회원가입 모드를 맞바꾼다
        SetMode(!_isSignUpMode);
    }

    private void OnInputChanged(string _)
    {
        // 입력이 바뀔 때마다 비밀번호 일치와 명세 통과 여부를 다시 보인다
        RefreshMatchMessage();
        RefreshValidation();
    }

    private void OnLoginButtonClicked()
    {
        // 이미 불러오는 중이면 두 번 불러오지 않도록 무시한다
        if (_isLoading)
        {
            return;
        }

        // 지금 모드에 맞는 일을 한다
        if (_isSignUpMode)
        {
            SignUp();
        }
        else
        {
            LogIn();
        }
    }

    private void SetMode(bool isSignUpMode)
    {
        // 모드를 기억하고 안내 글과 입력을 비운다
        _isSignUpMode = isSignUpMode;
        _messageText.text = string.Empty;
        _confirmInput.text = string.Empty;

        // 모드에 맞게 확인 칸, 제목, 버튼 글자, 전환 링크를 바꾼다
        _confirmGroup.SetActive(isSignUpMode);
        _titleText.text = isSignUpMode ? SignUpLabel : LogInLabel;
        _loginButtonLabel.text = isSignUpMode ? SignUpLabel : LogInLabel;
        _modeLinkText.text = isSignUpMode ? ToLogInLink : ToSignUpLink;

        // 바뀐 모드에 맞게 일치 안내와 버튼 상태를 갱신한다
        RefreshMatchMessage();
        RefreshValidation();
    }

    private void RefreshMatchMessage()
    {
        // 비밀번호와 확인 칸이 같은지 안내 글로 보인다
        _matchMessageText.text = _passwordInput.text == _confirmInput.text
            ? "비밀번호가 일치합니다"
            : "비밀번호가 일치하지 않습니다";
    }

    private void RefreshValidation()
    {
        // 이메일과 비밀번호가 명세를 지키는지, 가입 모드면 확인 칸이 같은지 검사한다
        bool isEmailValid = _emailSpecification.IsSatisfiedBy(_emailInput.text);
        bool isPasswordValid = _passwordSpecification.IsSatisfiedBy(_passwordInput.text);
        bool isConfirmValid = !_isSignUpMode || _passwordInput.text == _confirmInput.text;

        // 입력이 있는데 틀린 칸의 까닭을 안내 글로 보인다 (아직 비어 있는 칸은 나무라지 않는다)
        if (!isEmailValid && _emailInput.text.Length > 0)
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!isPasswordValid && _passwordInput.text.Length > 0)
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 모두 유효할 때만 버튼을 누를 수 있게 한다
        _loginButton.interactable = isEmailValid && isPasswordValid && isConfirmValid;
    }

    private void SignUp()
    {
        // 비밀번호와 확인 칸이 다르면 가입하지 않는다
        if (_passwordInput.text != _confirmInput.text)
        {
            _messageText.text = "비밀번호가 일치하지 않습니다.";
            return;
        }

        // 입력한 값으로 계정을 만든다
        if (!TryCreateAccount(out Account account))
        {
            return;
        }

        // 가입을 시도하고, 실패하면 까닭을 안내 글로 보인다
        AuthResult result = AccountManager.Instance.TrySignUp(account);
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason.Value);
            return;
        }

        // 성공하면 로그인 모드로 돌아가 비밀번호를 비우고 가입 완료를 알린다
        SetMode(false);
        _passwordInput.text = string.Empty;
        _messageText.text = "가입되었습니다. 로그인해 주세요.";
    }

    private void LogIn()
    {
        // 입력한 값으로 계정을 만든다
        if (!TryCreateAccount(out Account account))
        {
            return;
        }

        // 로그인을 시도하고, 실패하면 까닭을 안내 글로 보인다
        AuthResult result = AccountManager.Instance.TryLogIn(account);
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason.Value);
            return;
        }

        // 성공하면 로딩 화면을 보이며 GameScene을 연다
        _isLoading = true;
        StartCoroutine(LoadGameScene());
    }

    private bool TryCreateAccount(out Account account)
    {
        // 명세는 버튼을 막아 주지만, 계정을 만들 때도 한 번 더 확인해 까닭을 안내 글로 보인다
        try
        {
            account = new Account(_emailInput.text, _passwordInput.text);
            return true;
        }
        catch (ArgumentException exception)
        {
            _messageText.text = exception.Message;
            account = null;
            return false;
        }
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
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입한 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입하지 않은 이메일입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "요청에 실패했습니다.";
        }
    }
}

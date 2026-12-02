using UnityEngine;

public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elpsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        HandleAutoClick();
    }

    private void HandleAutoClick()
    {
        if (_capybara == null)
        {
            return;
        }

        _elpsed += Time.deltaTime;

        if (_elpsed < _interval)
        {
            return;
        }

        _elpsed = 0;
        _capybara.Hit(GameManager.Instance.AutoPower);
    }

}

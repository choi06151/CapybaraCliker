using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

// 맞은 자리에 대미지 숫자를 띄워 올리고 흐려지면 스스로 사라지는 클래스
public class DamageFloater : MonoBehaviour
{
    [SerializeField] private TextMeshPro _damageText;

    [Header("손 클릭")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;

    [Header("오리 공격")]
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("연출 시간")]
    [SerializeField] private float _popStartScale = 0.3f;
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _fadeDelay = 0.4f;

    private Sequence _sequence;

    private void Awake()
    {
        // 글자 칸이 비어 있으면 알리고 바로 돌려보낸다
        if (_damageText == null)
        {
            Debug.LogError($"{name}: DamageText(TextMeshPro) 칸이 비어 있어 대미지를 띄울 수 없습니다.", this);
            enabled = false;
        }
    }

    private void OnDisable()
    {
        // 풀로 돌아가거나 사라질 때 남은 트윈을 끊는다
        _sequence?.Kill();
    }

    public void Show(SClickInfo clickInfo)
    {
        // 글자 칸이 없으면 바로 풀로 돌려보낸다
        if (!enabled)
        {
            LeanPool.Despawn(gameObject);
            return;
        }

        // 맞은 위치에 대미지를 적는다
        transform.position = clickInfo.HitPoint;
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();

        // 클릭 종류에 따라 색과 크기를 정한다
        bool isAuto = clickInfo.ClickType == EClickType.Auto;
        Color color = isAuto ? _autoColor : _manualColor;
        float targetScale = isAuto ? _autoScale : _manualScale;

        // 재사용되므로 색과 크기를 처음 상태로 되돌려 시작한다
        color.a = 1f;
        _damageText.color = color;
        transform.localScale = Vector3.one * (targetScale * _popStartScale);

        // 튀어나오기, 위로 오르기, 흐려지기를 동시에 시작하고 끝나면 풀로 돌려보낸다
        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        _sequence.Join(transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Join(transform.DOMoveY(transform.position.y + _riseDistance, _riseDuration));
        _sequence.Insert(_fadeDelay, DOTween.To(() => _damageText.alpha, value => _damageText.alpha = value, 0f, _riseDuration - _fadeDelay));
        _sequence.OnComplete(() => LeanPool.Despawn(gameObject));
    }
}

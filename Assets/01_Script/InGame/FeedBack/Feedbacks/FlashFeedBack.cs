using DG.Tweening;
using UnityEngine;

// 맞았을 때 스프라이트 색을 잠깐 바꿨다가 되돌리는 깜빡임 연출 클래스 (자동 클릭은 기본으로 건너뜀)
public class FlashFeedBack : MonoBehaviour, IFeedback
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _flashColor = Color.red;
    [SerializeField] private float _flashDuration = 0.2f;

    // 자동 클릭에도 깜빡일지 여부
    [SerializeField] private bool _playOnAuto = false;

    private Color _originalColor;

    private void Awake()
    {
        // 지정하지 않았으면 자신 또는 자식에서 SpriteRenderer를 찾는다
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // 찾지 못하면 연출을 끄고 알린다
        if (_spriteRenderer == null)
        {
            Debug.LogWarning($"{name}: SpriteRenderer를 찾지 못해 FlashFeedBack을 끕니다.", this);
            enabled = false;
            return;
        }

        // 되돌아올 원래 색을 저장한다
        _originalColor = _spriteRenderer.color;
    }

    private void OnDestroy()
    {
        // 사라지는 오브젝트에 남은 트윈을 정리한다
        if (_spriteRenderer != null)
        {
            _spriteRenderer.DOKill();
        }
    }

    public void Play(SClickInfo clickInfo)
    {
        // 꺼져 있거나, 자동 클릭인데 자동에서는 재생하지 않는 설정이면 건너뛴다
        if (!enabled || (clickInfo.ClickType == EClickType.Auto && !_playOnAuto))
        {
            return;
        }

        // 진행 중인 연출을 멈추고 깜빡임 색에서 원래 색으로 되돌린다
        _spriteRenderer.DOKill();
        _spriteRenderer.color = _flashColor;
        _spriteRenderer.DOColor(_originalColor, _flashDuration);
    }
}

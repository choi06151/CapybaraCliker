using DG.Tweening;
using UnityEngine;

// 맞았을 때 비주얼을 통통 튀게 만드는 스케일 연출 클래스 (자동 클릭은 약하게)
public class ScaleFeedBack : MonoBehaviour, IFeedback
{
    [SerializeField] private Transform _visual;

    [SerializeField] private float _punchScale = 0.2f;
    [SerializeField] private float _punchDuration = 0.15f;
    [SerializeField] private int _punchVibrato = 5;
    [SerializeField] private float _punchElasticity = 0.5f;

    // 자동 클릭일 때 튀는 크기에 곱하는 비율
    [SerializeField] private float _autoScaleRate = 0.4f;

    private Vector3 _originalScale;

    private void Awake()
    {
        // 비주얼을 지정하지 않았으면 이 오브젝트 자신을 쓴다
        if (_visual == null)
        {
            _visual = transform;
        }

        // 연출이 끝나면 돌아올 원래 크기를 저장한다
        _originalScale = _visual.localScale;
    }

    private void OnDestroy()
    {
        // 사라지는 오브젝트에 남은 트윈을 정리한다
        if (_visual != null)
        {
            _visual.DOKill();
        }
    }

    public void Play(SClickInfo clickInfo)
    {
        // 클릭 종류에 따라 튀는 크기를 정한다
        float scale = clickInfo.ClickType == EClickType.Auto ? _punchScale * _autoScaleRate : _punchScale;

        // 진행 중인 연출을 멈추고 원래 크기로 되돌린다
        _visual.DOKill();
        _visual.localScale = _originalScale;

        // 원래 크기를 기준으로 튀는 연출을 재생한다
        _visual.DOPunchScale(_originalScale * scale, _punchDuration, _punchVibrato, _punchElasticity);
    }
}

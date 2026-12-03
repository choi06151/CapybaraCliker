using DG.Tweening;
using UnityEngine;

// 맞았을 때 비주얼을 좌우로 살짝 기울였다가 되돌리는 연출 클래스 (자동 클릭은 약하게)
public class TiltFeedBack : MonoBehaviour, IFeedback
{
    [SerializeField] private Transform _visual;

    [SerializeField] private float _tiltAngle = 8f;
    [SerializeField] private float _tiltDuration = 0.2f;
    [SerializeField] private int _tiltVibrato = 6;
    [SerializeField] private float _tiltElasticity = 0.5f;

    // 자동 클릭일 때 기울기에 곱하는 비율
    [SerializeField] private float _autoTiltRate = 0.4f;

    private Quaternion _originalRotation;

    private void Awake()
    {
        // 비주얼을 지정하지 않았으면 이 오브젝트 자신을 쓴다
        if (_visual == null)
        {
            _visual = transform;
        }

        // 연출이 끝나면 돌아올 원래 회전을 저장한다
        _originalRotation = _visual.localRotation;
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
        // 클릭 종류에 따라 기울기를 정하고, 기울이는 방향은 매번 좌우 중 하나로 고른다
        float angle = clickInfo.ClickType == EClickType.Auto ? _tiltAngle * _autoTiltRate : _tiltAngle;
        angle *= Random.value < 0.5f ? -1f : 1f;

        // 진행 중인 연출을 멈추고 원래 회전으로 되돌린다
        _visual.DOKill();
        _visual.localRotation = _originalRotation;

        // 2D 게임이므로 z축으로만 기울였다가 원래 회전으로 돌아온다
        _visual.DOPunchRotation(new Vector3(0f, 0f, angle), _tiltDuration, _tiltVibrato, _tiltElasticity);
    }
}

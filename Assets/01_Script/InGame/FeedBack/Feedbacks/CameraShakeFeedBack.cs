using DG.Tweening;
using UnityEngine;

// 맞았을 때 카메라를 짧게 흔드는 연출 클래스 (자동 클릭은 약하게)
public class CameraShakeFeedBack : MonoBehaviour, IFeedback
{
    [SerializeField] private float _shakeStrength = 0.15f;
    [SerializeField] private float _shakeDuration = 0.12f;
    [SerializeField] private int _shakeVibrato = 15;

    // 자동 클릭일 때 흔들림 세기에 곱하는 비율
    [SerializeField] private float _autoShakeRate = 0.3f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 카메라를 한 번만 찾는다
        Camera mainCamera = Camera.main;

        // 찾지 못하면 연출을 끄고 알린다
        if (mainCamera == null)
        {
            Debug.LogError($"{name}: MainCamera 태그가 붙은 카메라를 찾지 못해 CameraShakeFeedBack을 끕니다.", this);
            enabled = false;
            return;
        }

        // 흔들림이 끝나면 돌아올 원래 위치를 저장한다
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.position;
    }

    private void OnDestroy()
    {
        // 사라지는 오브젝트에 남은 트윈을 정리하고 카메라를 제자리로 돌린다
        if (_cameraTransform != null)
        {
            _cameraTransform.DOKill();
            _cameraTransform.position = _originalPosition;
        }
    }

    public void Play(SClickInfo clickInfo)
    {
        // 꺼져 있으면(카메라를 못 찾았으면) 재생하지 않는다
        if (!enabled)
        {
            return;
        }

        // 클릭 종류에 따라 흔들림 세기를 정한다
        float strength = clickInfo.ClickType == EClickType.Auto ? _shakeStrength * _autoShakeRate : _shakeStrength;

        // 진행 중인 흔들림을 멈추고 원래 위치에서 다시 시작한다
        _cameraTransform.DOKill();
        _cameraTransform.position = _originalPosition;

        // 2D 게임이므로 앞뒤(z) 흔들림 없이 x, y만 흔들고 끝나면 원래 위치로 돌아온다
        _cameraTransform.DOShakePosition(_shakeDuration, new Vector3(strength, strength, 0f), _shakeVibrato, 90f, false, true);
    }
}

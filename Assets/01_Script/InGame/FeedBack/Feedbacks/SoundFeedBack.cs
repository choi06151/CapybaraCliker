using UnityEngine;

// 맞았을 때 효과음을 재생하는 연출 클래스 (자동 클릭은 작게)
[RequireComponent(typeof(AudioSource))]
public class SoundFeedBack : MonoBehaviour, IFeedback
{
    [SerializeField] private float _minPitch = 0.8f;
    [SerializeField] private float _maxPitch = 1.1f;

    // 자동 클릭일 때 소리 크기에 곱하는 비율
    [SerializeField] private float _autoVolumeRate = 0.4f;

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void Play(SClickInfo clickInfo)
    {
        // 재생할 소리가 없으면 건너뛴다
        if (_audioSource.clip == null)
        {
            return;
        }

        // 클릭 종류에 따라 소리 크기를 정하고, 음높이는 매번 조금씩 바꾼다
        float volume = clickInfo.ClickType == EClickType.Auto ? _autoVolumeRate : 1f;
        _audioSource.pitch = Random.Range(_minPitch, _maxPitch);
        _audioSource.PlayOneShot(_audioSource.clip, volume);
    }
}

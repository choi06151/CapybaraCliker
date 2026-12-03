using UnityEngine;

// 맞은 자리에 파티클 이펙트를 터뜨리는 연출 클래스 (자동 클릭은 작게)
public class HitEffectFeedBack : MonoBehaviour, IFeedback
{
    [SerializeField] private GameObject _effectPrefab;

    // 이펙트가 모두 끝나는 데 걸리는 시간 (이 시간이 지나면 풀로 돌려보낸다)
    [SerializeField] private float _lifetime = 2f;

    // 자동 클릭일 때 이펙트 크기에 곱하는 비율
    [SerializeField] private float _autoScaleRate = 0.6f;

    private void Awake()
    {
        // 이펙트 프리팹 칸이 비어 있으면 알리고 연출을 끈다
        if (_effectPrefab == null)
        {
            Debug.LogError($"{name}: 이펙트 프리팹 칸이 비어 있어 HitEffectFeedBack을 끕니다.", this);
            enabled = false;
        }
    }

    public void Play(SClickInfo clickInfo)
    {
        // 꺼져 있으면(프리팹이 없으면) 재생하지 않는다
        if (!enabled)
        {
            return;
        }

        // 클릭 종류에 따라 크기를 정하고 팩토리에서 이펙트를 받는다
        float scale = clickInfo.ClickType == EClickType.Auto ? _autoScaleRate : 1f;
        FeedBackFactory.CreateEffect(_effectPrefab, clickInfo.HitPoint, scale, _lifetime);
    }
}

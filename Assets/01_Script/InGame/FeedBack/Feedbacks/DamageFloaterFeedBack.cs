using UnityEngine;

// 맞은 자리에 대미지 숫자 프리팹을 만들어 띄우는 연출 클래스
public class DamageFloaterFeedBack : MonoBehaviour, IFeedback
{
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    private void Awake()
    {
        // 프리팹 칸이 비어 있으면 알리고 연출을 끈다
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError($"{name}: DamageFloater 프리팹 칸이 비어 있어 DamageFloaterFeedBack을 끕니다.", this);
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

        // 팩토리에서 대미지 숫자를 받아 띄운다 (끝나면 스스로 풀로 돌아간다)
        FeedBackFactory.CreateDamageFloater(_damageFloaterPrefab, clickInfo);
    }
}

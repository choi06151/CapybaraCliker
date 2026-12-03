using Lean.Pool;
using UnityEngine;

// 대미지 숫자와 이펙트를 LeanPool에서 꺼내 준비해 주는 팩토리 (피드백은 Instantiate 대신 여기서 받는다)
public static class FeedBackFactory
{
    public static DamageFloater CreateDamageFloater(DamageFloater prefab, SClickInfo clickInfo)
    {
        // 풀에서 꺼낸 대미지 숫자에 클릭 정보를 넘겨 띄운다 (끝나면 스스로 풀로 돌아간다)
        DamageFloater floater = LeanPool.Spawn(prefab, clickInfo.HitPoint, Quaternion.identity);
        floater.Show(clickInfo);
        return floater;
    }

    public static GameObject CreateEffect(GameObject prefab, Vector3 position, float scale, float lifetime)
    {
        // 풀에서 꺼낸 이펙트를 위치와 크기에 맞춘다 (재사용되므로 크기를 프리팹 기준으로 다시 정한다)
        GameObject effect = LeanPool.Spawn(prefab, position, Quaternion.identity);
        effect.transform.localScale = prefab.transform.localScale * scale;

        // 이펙트가 끝날 시간이 지나면 풀로 돌려보낸다
        LeanPool.Despawn(effect, lifetime);
        return effect;
    }
}

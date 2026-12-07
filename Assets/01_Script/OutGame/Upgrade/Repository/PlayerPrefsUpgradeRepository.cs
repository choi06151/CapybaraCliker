using UnityEngine;

// 업그레이드 레벨을 계정(이메일)마다 따로 PlayerPrefs에 저장하고 불러오는 클래스
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 계정을 구별할 수 없으므로 만들 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new System.ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public void Save(IReadOnlyUpgrade upgrade)
    {
        // 레벨만 저장한다 (기획 값은 테이블에서 읽는다)
        PlayerPrefs.SetInt(GetKey(upgrade.Type), upgrade.Level);

        // 앱이 갑자기 꺼져도 잃지 않도록 바로 디스크에 쓴다
        PlayerPrefs.Save();
    }

    public Upgrade Load(UpgradeSpec spec)
    {
        // 저장된 레벨이 없으면 0으로 시작한다
        int level = PlayerPrefs.GetInt(GetKey(spec.Type), 0);

        // 범위를 벗어난 깨진 값이면 0으로 되돌린다
        if (level < 0 || level > spec.MaxLevel)
        {
            level = 0;
        }

        return new Upgrade(spec, level);
    }

    private string GetKey(UpgradeType type)
    {
        // 이메일과 업그레이드 종류마다 다른 키를 만든다 (예: a@b.com_Upgrade_ClickFlat)
        return _email + "_" + KeyPrefix + type;
    }
}

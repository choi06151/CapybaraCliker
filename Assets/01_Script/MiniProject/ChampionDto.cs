using System;

// 서버의 지역·챔피언 응답 JSON과 같은 모양의 데이터 클래스 모음 (JsonUtility용이라 필드 이름이 JSON 키와 같다)
[Serializable]
public class RegionListDto
{
    public RegionSummaryDto[] regions;
}

[Serializable]
public class RegionSummaryDto
{
    public string slug;
    public string name;
    public string image;
    public int count;
}

[Serializable]
public class RegionDetailDto
{
    public string slug;
    public string name;
    public string description;
    public string image;
    public ChampionSummaryDto[] champions;
}

[Serializable]
public class ChampionSummaryDto
{
    public string id;
    public string name;
    public string title;
    public string icon;
}

[Serializable]
public class ChampionDetailDto
{
    public string id;
    public string name;
    public string title;
    public string[] tags;
    public string region;
    public string region_slug;
    public string[] races;
    public ChampionStatsDto stats;
    public ChampionInfoDto info;
    public string short_bio;
    public string full_bio;
    public string quote;
    public string quote_author;
    public string icon;
    public string portrait;
}

[Serializable]
public class ChampionStatsDto
{
    public float hp;
    public float mp;
    public float movespeed;
    public float armor;
    public float spellblock;
    public float attackrange;
    public float attackdamage;
}

[Serializable]
public class ChampionInfoDto
{
    public int attack;
    public int defense;
    public int magic;
    public int difficulty;
}

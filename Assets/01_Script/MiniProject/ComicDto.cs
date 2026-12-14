using System;

// 서버의 코믹 응답 JSON과 같은 모양의 데이터 클래스 모음
[Serializable]
public class ComicListDto
{
    public ComicSummaryDto[] comics;
}

[Serializable]
public class ComicSummaryDto
{
    public string id;
    public string title;
    public string description;
    public string cover;
    public string section;
}

[Serializable]
public class ComicDetailDto
{
    public string id;
    public string title;
    public ComicChunkDto[] chunks;
}

[Serializable]
public class ComicChunkDto
{
    public string path;
    public int width;
    public int height;
}

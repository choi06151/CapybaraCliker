using UnityEngine;

// 클릭을 받으면 골드를 벌고 피드백 연출을 재생하는 카피바라 클래스
public class Capybara : MonoBehaviour
{
    private FeedBackContainer _feedBackContainer;

    private void Awake()
    {
        // 같은 오브젝트의 피드백 컨테이너를 가져온다 (없으면 연출만 건너뛴다)
        _feedBackContainer = GetComponent<FeedBackContainer>();
    }

    public void Hit(SClickInfo clickInfo)
    {
        // 골드를 얻는다
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, clickInfo.Damage));

        // 클릭 종류에 맞는 피드백을 재생한다
        if (_feedBackContainer != null)
        {
            _feedBackContainer.PlayAllFeedBacks(clickInfo);
        }
    }
}

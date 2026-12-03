using UnityEngine;

// 자식에 붙은 모든 피드백 연출을 모아 한꺼번에 재생하는 클래스
public class FeedBackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자신과 자식의 피드백을 미리 찾아 둔다
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void PlayAllFeedBacks(SClickInfo clickInfo)
    {
        // 클릭 정보를 넘겨 모든 피드백을 재생한다
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}

using UnityEngine;

//hit, when clicked
[RequireComponent(typeof(FeedbackContainer))]
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        // 자식에 있는 피드백 컨테이너를 찾아 둔다
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        Debug.Log($"Capybara hit! Damage {clickInfo.Damage}");

        GameManager gameManager = GameManager.Instance;
        if (gameManager == null) return;

        gameManager.EarnGold(clickInfo.Damage);

        // 피격 정보를 넘겨 연출을 모두 재생한다
        _feedbackContainer.PlayAll(clickInfo);

        //3.Sound
        //4.Camera
        //5.Damage
        //6.Fever
        //총 약 10개 정도
    }
}

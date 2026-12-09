using UnityEngine;

// 클릭이나 오리 공격을 맞아 골드를 올리고 연출을 재생하는 카피바라.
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
        // 피버 배율을 읽어 대미지에 곱한 새 피격 정보를 만든다 (FeverManager가 없으면 1배)
        FeverManager feverManager = FeverManager.Instance;
        double multiplier = feverManager != null ? feverManager.Fever.DamageMultiplier : 1;
        ClickInfo multipliedInfo = new ClickInfo(clickInfo.Damage * multiplier, clickInfo.HitPosition, clickInfo.ClickType);

        // 배율이 곱해진 대미지만큼 골드를 재화로 만들어 더한다
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, multipliedInfo.Damage));

        // 배율이 곱해진 피격 정보로 연출을 모두 재생한다
        _feedbackContainer.PlayAll(multipliedInfo);

        // 수동 클릭이면 마지막에 피버 게이지를 쌓는다 (30번째 클릭은 1배로 처리된다)
        if (clickInfo.ClickType == ClickType.Manul && feverManager != null)
        {
            feverManager.AddClick();
        }

        //3.Sound
        //4.Camera
        //5.Damage
        //6.Fever
        //총 약 10개 정도
    }
}

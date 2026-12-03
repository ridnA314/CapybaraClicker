using DG.Tweening;
using TMPro;
using UnityEngine;

//hit, when clicked
public class Capybara : MonoBehaviour
{
    private ScaleFeedback _scaleFeedback;
    private FlashFeedback _flashFeedback;

    private void Awake()
    {
        _scaleFeedback = GetComponentInChildren<ScaleFeedback>();
        _flashFeedback = GetComponentInChildren<FlashFeedback>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"Capybara hit! Damage {damage}");

        GameManager gameManager = GameManager.Instance;
        if (gameManager == null) return;

        gameManager.EarnGold(damage);

        _scaleFeedback.PlayScale();
        _flashFeedback.PlayFlash();

        //3.Sound
        //4.Camera
        //5.Damage
        //6.Fever
        //총 약 10개 정도
    }
}

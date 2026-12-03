using DG.Tweening;
using TMPro;
using UnityEngine;

//hit, when clicked
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"Capybara hit! Damage {damage}");

        GameManager gameManager = GameManager.Instance;
        if (gameManager == null) return;

        gameManager.EarnGold(damage);

        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play();
        }

        //3.Sound
        //4.Camera
        //5.Damage
        //6.Fever
        //총 약 10개 정도
    }
}

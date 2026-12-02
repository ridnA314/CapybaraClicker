using UnityEngine;

//hit, when clicked
public class Capybara : MonoBehaviour
{
    //how attack to Capybara
    //1. User : Mouse Click
    //2. Duck : Auto Click
    //3. Space Bar : Click
    // -> by Interaction
    public void Click()
    {

    }

    public void Hit(double damage)
    {
        Debug.Log($"Capybara hit! Damage {damage}");

        // GameManager가 있으면 대미지만큼 골드를 얻는다
        GameManager gameManager = GameManager.Instance;
        if (gameManager == null) return;

        gameManager.EarnGold(damage);
    }
}

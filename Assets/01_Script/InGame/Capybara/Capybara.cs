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
        GameManager.Instance?.EarnGold(damage);
    }
}

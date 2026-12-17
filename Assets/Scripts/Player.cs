using UnityEngine;
using TMPro;
public class Player : MonoBehaviour
{
    public int Money; 
    public TMP_Text moneyText;
    void Start()
    {
        ChangeMoney(Money);
    }
    public void ChangeMoney(int m)
    {
        Money += m;
        if (moneyText != null)
        {
            moneyText.text = Money.ToString();
        }
    }
    
}

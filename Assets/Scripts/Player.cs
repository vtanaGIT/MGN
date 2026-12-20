using UnityEngine;
using TMPro;
public class Player : MonoBehaviour
{
    [SerializeField]private int Money; 
    public TMP_Text moneyText;
    public GameObject store;
    public GameObject inventory;
    public Grid grid;
    void Start()
    {
        if (moneyText != null)
        {
            moneyText.text = Money.ToString();
        }
    }
    public int GetMoney() { return Money; }
    public void ChangeMoney(int m)
    {
        Money += m;
        if (moneyText != null)
        {
            moneyText.text = Money.ToString();
        }
    }
    public void OpenStore()
    {
        store.SetActive(!store.activeSelf);
    }
    public void OpenInventory()
    {
        inventory.SetActive(!inventory.activeSelf);
    }
}

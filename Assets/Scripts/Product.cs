using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class Product : MonoBehaviour
{
    [SerializeField]private int price;
    public GameObject obj;
    public TextMeshProUGUI t;
    public Image im;
    private Sprite sp;
    private void Start()
    {
        t.text = price.ToString();
        sp = im.sprite;
    }
    public void ChangePrice(int pr)
    {
        price = pr;
        t.text = price.ToString();
    }
    public void Buying()
    {
        if(Camera.main.GetComponent<Player>().GetMoney() - price >= 0&& Camera.main.GetComponent<Player>().inventory.GetComponent<Inventory>().TryFill(sp,obj))
        {
            Camera.main.GetComponent<Player>().ChangeMoney(-price);
        }
    }
}

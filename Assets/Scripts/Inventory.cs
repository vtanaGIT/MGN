using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public InventorySlot[] slots = new InventorySlot[54];
    void Start()
    {
        slots = GetComponentsInChildren<InventorySlot>();
        this.gameObject.SetActive(false);
    }

    public bool TryFill(Sprite s,GameObject g)
    {
        for(int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].isFull)
            {
                slots[i].isFull=true;
                slots[i].Image.GetComponent<Image>().sprite = s;
                slots[i].Object = g;
                slots[i].Button.SetActive(true);
                slots[i].Image.GetComponent<Image>().color = Color.white;
                return true;
            }
        }
        return false;
    }
}

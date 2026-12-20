using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class InventorySlot : MonoBehaviour
{
    public bool isFull =false;
    public GameObject Image;
    public GameObject Button;
    public GameObject Object;
    public Color baseColor = new Color(96,96,96);

    public void Place()
    {
        if (isFull&&!Object.GetComponent<Drag2D>())
        {
            
            Image.GetComponent<Image>().sprite = null;
            Image.GetComponent<Image>().color = baseColor;
            Button.SetActive(false);
            isFull = false;
            Instantiate(Object);
            Object = null;
            GetComponentInParent<Inventory>().gameObject.SetActive(false);
        }
        else if(isFull && Object.GetComponent<Drag2D>())
        {
            bool a = false;
            Grid g = Camera.main.gameObject.GetComponent<Player>().grid;
            for (int i = 0; i < g.tiles.GetLength(0); i++)
            {
                for (int j = 0; j < g.tiles.GetLength(1); j++)
                {
                    if (g.tiles[i, j] == null) { continue; }
                    foreach (string s in Object.GetComponent<Drag2D>().groundTypes)
                    {
                        if (g.tiles[i, j].GetComponent<Ground>().type == s)
                        {
                            Image.GetComponent<Image>().sprite = null;
                            Image.GetComponent<Image>().color = baseColor;
                            Button.SetActive(false);
                            isFull = false;
                            Instantiate(Object);
                            Object = null;
                            GetComponentInParent<Inventory>().gameObject.SetActive(false);
                            a = true;
                            break;
                        }
                    }
                    if (a)
                    {
                        break;
                    }
                }
                if (a)
                {
                    break;
                }
            }
        }

    }
}

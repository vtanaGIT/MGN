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
        // еда появляется, только если на карте есть кого кормить, иначе остаётся в инвентаре
        if (isFull && Object.TryGetComponent(out Food food) && !food.HasTarget()) return;

        if (isFull&&!Object.GetComponent<Drag2D>())
        {
            
            Sprite icon = Image.GetComponent<Image>().sprite; // запоминаем иконку, пока не очистили
            Image.GetComponent<Image>().sprite = null;
            Image.GetComponent<Image>().color = baseColor;
            Button.SetActive(false);
            isFull = false;
            GameObject spawned = Instantiate(Object);
            // у еды без своего спрайта берём картинку из инвентаря
            if (spawned.TryGetComponent(out Food spawnedFood) && spawned.GetComponent<SpriteRenderer>().sprite == null)
                spawned.GetComponent<SpriteRenderer>().sprite = icon;
            Object = null;
            GetComponentInParent<Inventory>().gameObject.SetActive(false);
        }
        else if(isFull && Object.GetComponent<Drag2D>())
        {
            // печка: любой грунт, проверять типы не нужно
            if (Object.GetComponent<Drag2D>().anyGround)
            {
                Image.GetComponent<Image>().sprite = null;
                Image.GetComponent<Image>().color = baseColor;
                Button.SetActive(false);
                isFull = false;
                Instantiate(Object);
                Object = null;
                GetComponentInParent<Inventory>().gameObject.SetActive(false);
                return;
            }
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

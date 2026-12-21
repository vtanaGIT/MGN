using Unity.VisualScripting;
using UnityEngine;

public class Component : MonoBehaviour
{
    public string type;
    public void Combine(GameObject o2)
    {
        bool a = true;
        if(type + o2.GetComponent<Component>().type == "PlantStone"||type + o2.GetComponent<Component>().type == "StonePlant")
        {
            name = "Components/PlantStone";
        }
        else
        {
             a = false;
        }
        if (a)
        {
            GameObject o = Instantiate(Resources.Load<GameObject>(name), transform.position, transform.rotation);
            o.GetComponent<Drag2D>().startPosition = o2.GetComponent<Drag2D>().startPosition;
            o.GetComponent<Drag2D>().targetSlot = o2.GetComponent<Drag2D>().targetSlot;
            o.GetComponent<Drag2D>().Planting = false;
            Destroy(o2);
            Destroy(this.gameObject);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

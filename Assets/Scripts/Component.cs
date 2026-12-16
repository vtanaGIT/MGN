using Unity.VisualScripting;
using UnityEngine;

public class Component : MonoBehaviour
{
    public string type;
    public void Combine(GameObject o2)
    {
        bool a = true;
        if(type + o2.GetComponent<Component>().type == "BoyFire"||type + o2.GetComponent<Component>().type == "FireBoy")
        {
            name = "Components/FireBoy";
        }
        else if(type == o2.GetComponent<Component>().type&&type == "Boy")
        {
            name = "Components/FemBoy";
        }
        else if (type == o2.GetComponent<Component>().type && type == "Fire")
        {
            name = "Components/BigFire";
        }
        else
        {
             a = false;
        }
        if (a)
        {
            GameObject o = Instantiate(Resources.Load<GameObject>(name), transform.position, transform.rotation);
            o.GetComponent<Drag2D>().startPosition = o2.GetComponent<Drag2D>().startPosition;
            Destroy(o2);
            Destroy(this.gameObject);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

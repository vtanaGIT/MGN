using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class Drag2D : MonoBehaviour
{
    private Vector3 offset;
    private Camera mainCamera;
    public Vector3 startPosition;
    public bool onPlace = true;
    public bool isDragging = false;
    [SerializeField]private List<Collider2D> targetSlots = new List<Collider2D>();
    public Ground targetSlot = null;
    private bool canCombine = false;
    public GameObject combineTarget = null;
    public string[] groundTypes;
    public ParticleSystem plusOneParticles;
    public bool Planting;

    public float RateTime;
    private float t;
    public void AddCoin()
    {
        plusOneParticles.transform.position = transform.position;
        plusOneParticles.Emit(1);
        mainCamera.gameObject.GetComponent<Player>().ChangeMoney(1);

    }
    void Awake()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, -1);
        t = RateTime;
        mainCamera = Camera.main;
        startPosition = transform.position;
        if(combineTarget != null)
        {
            startPosition = combineTarget.transform.position;
        }
    }

    private void OnMouseDown()
    {
        transform.position = new Vector3(transform.position.x, transform.position.y, -2);
        Vector3 mouseWorld = GetMouseWorldPosition();
        offset = transform.position - mouseWorld;
        

    }
    private void OnMouseUp()
    {
        isDragging = false;
        transform.position = new Vector3(transform.position.x, transform.position.y, -1);
        if (targetSlots.Count != 0)
        {
            float magn = 999999999f;
            foreach (var slot in targetSlots)
            {

                float dist = Vector2.Distance(slot.transform.position, transform.position);
                if (dist <= magn)
                {
                    magn = dist;
                    targetSlot = slot.gameObject.GetComponent<Ground>();
                    startPosition = new Vector3(slot.transform.position.x, slot.transform.position.y, -1);
                }
            }
            targetSlot.isOccupied = true;
            
            

        }

        if (canCombine)
        {
            GetComponent<Component>().Combine(combineTarget);
        }
    }

    private void OnMouseDrag()
    {
        if (targetSlot != null)
        {
            targetSlot.isOccupied = false;
        }
        isDragging = true;
        Vector3 targetPos = GetMouseWorldPosition() + offset;
        targetPos.z = -2 ; 
        transform.position = targetPos;
    }
    void Update()
    {
        if (Planting)
        {
            startPosition = GetMouseWorldPosition();
            transform.position = GetMouseWorldPosition();
            if (Input.GetMouseButton(0))
            {
                if (targetSlots.Count !=0)
                {
                    float magn = 999999999f;
                    foreach (var slot in targetSlots)
                    {

                        float dist = Vector2.Distance(slot.transform.position, transform.position);
                        if (dist <= magn)
                        {
                            magn = dist;
                            targetSlot = slot.GetComponent<Ground>();
                        }
                    }
                    startPosition = targetSlot.gameObject.transform.position;
                    targetSlot.isOccupied = true;
                    isDragging = false;
                    Planting = false;
                }
            }
        }
        t-= Time.deltaTime;
        if (t < 0&&!isDragging&&onPlace)
        {
            t = RateTime;
            AddCoin();
        }
        if (Vector3.Distance(transform.position, startPosition) > 0.01f)
        {
            onPlace = false;
        }
        else
        {
            transform.position = startPosition;
            onPlace = true;
        }
        if (!isDragging && !onPlace)
        {
            transform.position = Vector3.Lerp(transform.position, startPosition, 10 * Time.deltaTime);
        }
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Slot")&&other.gameObject.GetComponent<Ground>().isOccupied == false)
        {
            string s1 = other.gameObject.GetComponent<Ground>().type;
            foreach (string s in groundTypes)
            {
                if(s == s1)
                {
                    targetSlots.Add(other);
                }
            }

        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        foreach (var slot in targetSlots)
        {
            if (slot == other)
            {
                targetSlots.Remove(slot);
                break;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.GetComponent<Drag2D>() != null)
        {
            canCombine = true;
            combineTarget = collision.gameObject;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Drag2D>() != null)
        {
            canCombine = false;
            combineTarget = null;
        }
    }
    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z;
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
        worldPos.z = transform.position.z; 
        return worldPos;
    }

}

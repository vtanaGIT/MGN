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
    private bool isDragging = false;
    private List<Collider2D> targetSlots = new List<Collider2D>();
    private bool canCombine = false;
    public GameObject combineTarget = null;
    public string[] groundTypes;
    public ParticleSystem plusOneParticles;

    public float RateTime;
    private float t;
    public void AddCoin()
    {
        plusOneParticles.transform.position = transform.position;
        plusOneParticles.Emit(1);
    }
    void Awake()
    {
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
        Vector3 mouseWorld = GetMouseWorldPosition();
        offset = transform.position - mouseWorld;
        

    }
    private void OnMouseUp()
    {
        float magn = 999999999f;
        Vector3 a = Vector3.zero;
        foreach (var slot in targetSlots)
        {
            if ((slot.transform.position - transform.position).magnitude <= magn)
            {
                magn = (slot.transform.position - transform.position).magnitude;
                startPosition = slot.transform.position;
            }
        }
        isDragging = false;
        if (canCombine)
        {
            GetComponent<Component>().Combine(combineTarget);
        }
    }

    private void OnMouseDrag()
    {
        isDragging = true;
        transform.position = GetMouseWorldPosition() + offset;
    }
    void Update()
    {
        t-= Time.deltaTime;
        if (t < 0)
        {
            t = RateTime;
            AddCoin();
        }
        if(transform.position != startPosition)
        {
            onPlace = false;
        }
        else
        {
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
                    other.gameObject.GetComponent<Ground>().isOccupied = true;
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
                other.gameObject.GetComponent<Ground>().isOccupied = false;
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
        return mainCamera.ScreenToWorldPoint(mousePos);
    }

}

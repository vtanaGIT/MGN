using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class Drag2D : MonoBehaviour
{
    private Vector3 offset;
    private Camera mainCamera;
    public Vector3 startPosition;
    [SerializeField] private bool onPlace = true;
    [SerializeField] private bool isDragging = false;
    [SerializeField] private List<Collider2D> targetSlots = new List<Collider2D>();
    private bool canCombine = false;
    private GameObject combineTarget = null;
    void Awake()
    {
        mainCamera = Camera.main;
        startPosition = transform.position;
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
        if (other.CompareTag("Slot")&&other.gameObject.GetComponent<Slot>().isOccupied == false)
        {
            targetSlots.Add(other);
            other.gameObject.GetComponent<Slot>().isOccupied = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        foreach (var slot in targetSlots)
        {
            if (slot == other)
            {
                other.gameObject.GetComponent<Slot>().isOccupied = false;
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

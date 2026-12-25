using System.Collections.Generic;
using UnityEngine;

public class Drag2D : MonoBehaviour
{
    private Vector3 offset;
    private Camera mainCamera;
    public Vector3 startPosition;
    public bool onPlace = true;
    public bool isDragging = false;
    private readonly List<Collider2D> nearSlots = new List<Collider2D>(); // ВСЕ клетки рядом
    public Ground targetSlot = null;
    public string[] groundTypes;
    public ParticleSystem plusOneParticles;
    public bool Planting;
    public bool anyGround;          // можно ставить на любой грунт (печка)
    public bool earnsCoins = true;  // приносит ли монеты

    // пока монстр занят (питомник), он идёт к заданной точке, не таскается и не зарабатывает
    [System.NonSerialized] public bool hasForcedTarget;
    [System.NonSerialized] public Vector3 forcedTarget;
    [System.NonSerialized] public float forcedSpeed = 2f;
    [System.NonSerialized] public bool hidden; // спрятан внутри питомника (для XpBar)

    public float RateTime;
    private float t;

    void Awake()
    {
        t = RateTime;
        mainCamera = Camera.main;
        startPosition = transform.position;
    }

    void Start()
    {
        // для монстров, заранее расставленных в сцене
        if (targetSlot != null) PlaceOn(targetSlot);
    }

    public void PlaceOn(Ground slot)
    {
        if (targetSlot != null && targetSlot.occupant == this) targetSlot.occupant = null;
        targetSlot = slot;
        slot.occupant = this;
        Vector3 p = slot.transform.position;
        startPosition = new Vector3(p.x, p.y, p.y * 0.01f - 1f); // кто ниже, тот спереди
    }

    private bool Fits(Ground slot) => anyGround || System.Array.IndexOf(groundTypes, slot.type) >= 0;

    private Ground NearestSlot()
    {
        Ground best = null;
        float bestDist = float.MaxValue;
        foreach (Collider2D c in nearSlots)
        {
            float d = Vector2.Distance(c.transform.position, transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = c.GetComponent<Ground>();
            }
        }
        return best;
    }

    private void OnMouseDown()
    {
        if (Planting || hasForcedTarget) return;
        offset = transform.position - GetMouseWorldPosition();
    }

    private void OnMouseDrag()
    {
        if (Planting || hasForcedTarget) return;
        isDragging = true;
        Vector3 p = GetMouseWorldPosition() + offset;
        p.z = -3f;
        transform.position = p;
    }

    private void OnMouseUp()
    {
        if (Planting || !isDragging) return;
        isDragging = false;

        Ground slot = NearestSlot();
        if (slot == null || slot == targetSlot) return; // вернётся на место

        //if (slot.occupant != null)
        //{
        //    // слияние только если бросили на клетку другого монстра (печка и т.п. не сливаются)
        //    if (TryGetComponent(out Component mine) && slot.occupant.TryGetComponent(out Component theirs))
        //        mine.Combine(theirs);
        //}
        if (slot.occupant == null && Fits(slot))
        {
            PlaceOn(slot);
        }
    }

    void Update()
    {
        if (Planting)
        {
            transform.position = GetMouseWorldPosition();
            startPosition = transform.position;
            if (Input.GetMouseButtonDown(0))
            {
                Ground slot = NearestSlot();
                if (slot != null && !slot.isOccupied && Fits(slot))
                {
                    PlaceOn(slot);
                    Planting = false;
                }
            }
            return; // пока не посажен, монет не приносит
        }

        if (hasForcedTarget)
        {
            transform.position = Vector3.MoveTowards(transform.position, forcedTarget, forcedSpeed * Time.deltaTime);
            onPlace = false;
            return; // пока монстр занят, монет не приносит
        }

        if (!isDragging)
        {
            transform.position = Vector3.Lerp(transform.position, startPosition, 10 * Time.deltaTime);
            if (Vector3.Distance(transform.position, startPosition) <= 0.01f)
                transform.position = startPosition;
        }
        onPlace = !isDragging && transform.position == startPosition;

        t -= Time.deltaTime;
        if (t < 0 && onPlace && earnsCoins)
        {
            t = RateTime;
            AddCoin();
        }
    }

    public void AddCoin()
    {
        plusOneParticles.transform.position = transform.position;
        plusOneParticles.Emit(1);
        mainCamera.GetComponent<Player>().ChangeMoney(1);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Slot") && !nearSlots.Contains(other)) nearSlots.Add(other);
    }

    private void OnTriggerExit2D(Collider2D other) => nearSlots.Remove(other);

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z;
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
        worldPos.z = transform.position.z;
        return worldPos;
    }
}

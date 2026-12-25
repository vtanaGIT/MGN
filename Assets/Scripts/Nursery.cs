using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Питомник (станция разведения): ставится на любой грунт. Два монстра максимального уровня
// с разными элементами идут в питомник, через время выходят обратно, а в инвентарь приходит яйцо.
// Каждый элемент родителей передаётся яйцу независимо с шансом inheritChance.
public class Nursery : MonoBehaviour
{
    public enum State { Idle, Walking, Breeding, Returning }

    [SerializeField, Min(1)] private int requiredLevel = 4;      // нужный уровень родителей
    [SerializeField] private float breedSeconds = 60f;           // сколько длится разведение
    [SerializeField] private float walkSpeed = 2f;               // скорость, с которой монстры идут
    [SerializeField, Range(0f, 1f)] private float inheritChance = 0.9f;
    [SerializeField] private bool requireNoSharedElements = false; // true: у родителей не должно быть общих элементов
    [SerializeField] private GameObject eggPrefab;               // префаб яйца (Resources/Eggs)

    private State state = State.Idle;
    private readonly Drag2D[] parents = new Drag2D[2];
    private float timeLeft;
    private GameObject eggObject; // готовое яйцо, ждёт места в инвентаре
    private Vector3 pressMouse;
    private bool pressed;

    public State Current => state;
    public bool Busy => state != State.Idle || eggObject != null;
    public bool EggWaiting => eggObject != null;
    public float TimeLeft => timeLeft;
    public int RequiredLevel => requiredLevel;
    public float BreedSeconds => breedSeconds;
    public int InheritPercent => Mathf.RoundToInt(inheritChance * 100f);

    private void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null) sr.sprite = PlaceholderSprite();
    }

    // подходит ли монстр: посажен, не занят, нужного уровня
    public bool IsEligible(Component monster)
    {
        if (monster == null || monster.Elements.Length == 0) return false;
        Drag2D drag = monster.GetComponent<Drag2D>();
        return drag != null && !drag.Planting && !drag.hasForcedTarget && monster.Level >= requiredLevel;
    }

    // текст ошибки, если пара не подходит, иначе null
    public string CheckPair(Component a, Component b)
    {
        if (a == null || b == null) return "Выбери двух монстров";
        if (a == b) return "Нужны два разных монстра";

        HashSet<string> setA = new HashSet<string>(a.Elements);
        HashSet<string> setB = new HashSet<string>(b.Elements);
        if (setA.SetEquals(setB)) return "Нужны монстры с разными элементами";
        if (requireNoSharedElements && setA.Overlaps(setB)) return "Элементы родителей не должны совпадать";
        return null;
    }

    public string StartBreeding(Component a, Component b)
    {
        if (Busy) return "Питомник занят";
        string error = CheckPair(a, b);
        if (error != null) return error;
        if (!IsEligible(a) || !IsEligible(b)) return "Нужны монстры " + requiredLevel + " уровня";

        parents[0] = a.GetComponent<Drag2D>();
        parents[1] = b.GetComponent<Drag2D>();
        foreach (Drag2D parent in parents) SendTo(parent, new Vector3(transform.position.x, transform.position.y, parent.transform.position.z));
        state = State.Walking;
        return null;
    }

    private void SendTo(Drag2D monster, Vector3 target)
    {
        monster.forcedTarget = target;
        monster.forcedSpeed = walkSpeed;
        monster.hasForcedTarget = true;
    }

    private void Update()
    {
        if (state != State.Idle && (parents[0] == null || parents[1] == null))
        {
            Abort();
            return;
        }

        switch (state)
        {
            case State.Walking:
                if (AllArrived())
                {
                    foreach (Drag2D parent in parents) SetHidden(parent, true);
                    timeLeft = breedSeconds;
                    state = State.Breeding;
                }
                break;

            case State.Breeding:
                timeLeft -= Time.deltaTime;
                if (timeLeft <= 0f)
                {
                    timeLeft = 0f;
                    FinishBreeding();
                }
                break;

            case State.Returning:
                if (AllArrived())
                {
                    foreach (Drag2D parent in parents) parent.hasForcedTarget = false; // дальше сами встанут на место
                    state = State.Idle;
                }
                break;
        }

        if (eggObject != null) TryDeliver();
    }

    private bool AllArrived()
    {
        foreach (Drag2D parent in parents)
            if (Vector3.Distance(parent.transform.position, parent.forcedTarget) > 0.02f) return false;
        return true;
    }

    // яйцо готово, родители выходят и идут на свои клетки
    private void FinishBreeding()
    {
        CreateEgg();
        foreach (Drag2D parent in parents)
        {
            SetHidden(parent, false);
            SendTo(parent, parent.startPosition);
        }
        state = State.Returning;
    }

    private void CreateEgg()
    {
        if (eggPrefab == null)
        {
            Debug.LogError("У питомника не задан префаб яйца (Egg Prefab)");
            return;
        }

        // каждый элемент родителей наследуется независимо
        HashSet<string> pool = new HashSet<string>();
        foreach (Drag2D parent in parents)
            foreach (string element in parent.GetComponent<Component>().Elements) pool.Add(element);

        List<string> inherited = new List<string>();
        foreach (string element in pool)
            if (Random.value < inheritChance) inherited.Add(element);

        // шаблон яйца хранится выключенным, пока оно лежит в инвентаре
        eggObject = Instantiate(eggPrefab);
        eggObject.name = "Egg";
        if (!eggObject.TryGetComponent(out Egg egg)) egg = eggObject.AddComponent<Egg>();
        egg.elements = inherited.ToArray();
        eggObject.SetActive(false);
    }

    // кладём яйцо в инвентарь; если места нет, ждём
    private void TryDeliver()
    {
        Inventory inventory = Camera.main.GetComponent<Player>().inventory.GetComponent<Inventory>();
        SpriteRenderer sr = eggObject.GetComponent<SpriteRenderer>();
        Sprite icon = sr != null ? sr.sprite : null;

        if (inventory.TryFill(icon, eggObject)) eggObject = null;
    }

    private void Abort()
    {
        foreach (Drag2D parent in parents)
        {
            if (parent == null) continue;
            SetHidden(parent, false);
            parent.hasForcedTarget = false;
        }
        state = State.Idle;
    }

    // спрятать монстра внутри питомника: без картинки, без коллайдера, без полоски опыта
    private static void SetHidden(Drag2D monster, bool hide)
    {
        monster.hidden = hide;
        foreach (SpriteRenderer sr in monster.GetComponentsInChildren<SpriteRenderer>()) sr.enabled = !hide;
        Collider2D col = monster.GetComponent<Collider2D>();
        if (col != null) col.enabled = !hide;
    }

    // клик (а не перетаскивание) по питомнику открывает меню
    private void OnMouseDown()
    {
        pressed = !(TryGetComponent(out Drag2D drag) && drag.Planting) && !OverUI();
        pressMouse = Input.mousePosition;
    }

    private void OnMouseUp()
    {
        if (!pressed) return;
        pressed = false;
        if (OverUI()) return;
        if ((Input.mousePosition - pressMouse).sqrMagnitude < 100f) NurseryUI.Open(this);
    }

    private static bool OverUI() => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

    private static Sprite PlaceholderSprite()
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                bool border = x < 4 || y < 4 || x >= size - 4 || y >= size - 4;
                texture.SetPixel(x, y, border ? new Color(0.2f, 0.1f, 0.3f) : new Color(0.5f, 0.3f, 0.65f));
            }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}

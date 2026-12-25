using UnityEngine;
using UnityEngine.EventSystems;

// Еда из инвентаря: следует за мышью, клик по монстру - покормить, правый клик - убрать обратно
[RequireComponent(typeof(SpriteRenderer))]
public class Food : MonoBehaviour
{
    [SerializeField, Min(1)] private int xp = 50; // сколько опыта даёт

    public string[] monsterTypes; // кого можно кормить (как groundTypes у монстров)

    private Camera mainCamera;

    public bool CanFeed(Component monster)
    {
        Drag2D drag = monster.GetComponent<Drag2D>();
        return drag != null && !drag.Planting && !drag.hasForcedTarget
            && monster.Level < monster.MaxLevel
            && System.Array.IndexOf(monsterTypes, monster.type) >= 0;
    }

    // есть ли на карте хоть один подходящий монстр
    public bool HasTarget()
    {
        foreach (Component monster in FindObjectsByType<Component>(FindObjectsSortMode.None))
        {
            if (CanFeed(monster)) return true;
        }
        return false;
    }

    private void Start()
    {
        mainCamera = Camera.main;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr.sprite == null) sr.sprite = PlaceholderSprite(); // пока нет картинки - рисуем кружок
        sr.sortingOrder = 100; // поверх монстров и клеток
        FollowMouse();
    }

    private static Sprite PlaceholderSprite()
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size);
        Vector2 center = new Vector2(size - 1, size - 1) / 2f;

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                bool inside = Vector2.Distance(new Vector2(x, y), center) <= size / 2f;
                texture.SetPixel(x, y, inside ? new Color(1f, 0.6f, 0.1f) : Color.clear);
            }
        }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private void Update()
    {
        Vector2 mouse = FollowMouse();

        if (Input.GetMouseButtonDown(1))
        {
            ReturnToInventory();
            return;
        }

        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return; // клик по UI

        Component monster = MonsterAt(mouse);
        if (monster == null) return; // мимо или не тот монстр - еду не тратим

        monster.AddXp(xp);
        Destroy(gameObject);
    }

    private Vector2 FollowMouse()
    {
        Vector3 mouse = Input.mousePosition;
        mouse.z = -mainCamera.transform.position.z;
        Vector3 world = mainCamera.ScreenToWorldPoint(mouse);
        transform.position = new Vector3(world.x, world.y, -5f);
        return world;
    }

    // если под курсором несколько монстров, берём того, что спереди
    private Component MonsterAt(Vector2 point)
    {
        Component front = null;
        foreach (Collider2D hit in Physics2D.OverlapPointAll(point))
        {
            Component monster = hit.GetComponent<Component>();
            if (monster == null || !CanFeed(monster)) continue;

            if (front == null || monster.transform.position.z < front.transform.position.z)
                front = monster;
        }
        return front;
    }

    private void ReturnToInventory()
    {
        Inventory inventory = mainCamera.GetComponent<Player>().inventory.GetComponent<Inventory>();
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        GameObject prefab = Resources.Load<GameObject>("Food/" + name.Replace("(Clone)", ""));
        if (prefab != null && inventory.TryFill(sprite, prefab))
            Destroy(gameObject);
    }
}

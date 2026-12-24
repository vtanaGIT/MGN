using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Печка: ставится на любой грунт, за деньги готовит еду по рецептам из префаба,
// после таймера еда уходит в инвентарь. Клик по печке открывает меню.
public class Oven : MonoBehaviour
{
    [Serializable]
    public class Recipe
    {
        public string title = "Еда";
        public GameObject food;   // префаб еды из Resources/Food
        public int price = 10;    // цена приготовления
        public float seconds = 30f;
        public int section = 1;      // раздел (1, 2, ...); следующий открывается, когда куплены все рецепты предыдущего
        public int unlockPrice = 0;  // цена открытия рецепта, 0 - открыт с начала
    }

    public Recipe[] recipes;

    private int cookingIndex = -1; // -1 - печка свободна
    private float timeLeft;
    private bool ready;            // еда готова, но в инвентаре не было места
    private Vector3 pressMouse;
    private bool pressed;

    public bool Busy => cookingIndex >= 0;
    public bool IsReady => ready;
    public float TimeLeft => timeLeft;
    public Recipe Current => cookingIndex >= 0 ? recipes[cookingIndex] : null;

    // открытые рецепты общие для всех печек (на время игры)
    private static readonly HashSet<string> unlocked = new HashSet<string>();

    private static string Key(Recipe r) => r.title + "|" + (r.food != null ? r.food.name : "");

    public bool IsUnlocked(Recipe r) => r.unlockPrice <= 0 || unlocked.Contains(Key(r));

    public int SectionCount
    {
        get
        {
            int max = 1;
            if (recipes != null) foreach (Recipe r in recipes) max = Mathf.Max(max, r.section);
            return max;
        }
    }

    // раздел открыт, если все рецепты в предыдущих разделах куплены
    public bool IsSectionOpen(int section)
    {
        if (recipes == null) return true;
        foreach (Recipe r in recipes)
            if (r.section < section && !IsUnlocked(r)) return false;
        return true;
    }

    // покупка рецепта; возвращает текст ошибки или null
    public string Unlock(int index)
    {
        if (recipes == null || index < 0 || index >= recipes.Length) return "Выбери рецепт";
        Recipe recipe = recipes[index];
        if (IsUnlocked(recipe)) return null;
        if (!IsSectionOpen(recipe.section)) return "Раздел ещё закрыт";

        Player player = Camera.main.GetComponent<Player>();
        if (player.GetMoney() < recipe.unlockPrice) return "Не хватает денег";

        player.ChangeMoney(-recipe.unlockPrice);
        unlocked.Add(Key(recipe));
        return null;
    }

    private void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null) sr.sprite = PlaceholderSprite();
    }

    // возвращает текст ошибки или null, если готовка началась
    public string StartCooking(int index)
    {
        if (Busy) return "Печка занята";
        if (recipes == null || index < 0 || index >= recipes.Length || recipes[index].food == null)
            return "Выбери еду";

        Player player = Camera.main.GetComponent<Player>();
        Recipe recipe = recipes[index];
        if (!IsSectionOpen(recipe.section) || !IsUnlocked(recipe)) return "Рецепт закрыт";
        if (player.GetMoney() < recipe.price) return "Не хватает денег";

        player.ChangeMoney(-recipe.price);
        cookingIndex = index;
        timeLeft = recipe.seconds;
        ready = false;
        return null;
    }

    private void Update()
    {
        if (!Busy) return;

        if (!ready)
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                ready = true;
            }
        }
        if (ready) TryDeliver();
    }

    // кладём готовую еду в инвентарь; если места нет, ждём
    private void TryDeliver()
    {
        Recipe recipe = Current;
        Inventory inventory = Camera.main.GetComponent<Player>().inventory.GetComponent<Inventory>();
        SpriteRenderer foodSprite = recipe.food.GetComponent<SpriteRenderer>();
        Sprite icon = foodSprite != null ? foodSprite.sprite : null;

        if (inventory.TryFill(icon, recipe.food))
        {
            cookingIndex = -1;
            ready = false;
        }
    }

    // клик (а не перетаскивание) по печке открывает меню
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
        if ((Input.mousePosition - pressMouse).sqrMagnitude < 100f) OvenUI.Open(this);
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
                texture.SetPixel(x, y, border ? new Color(0.25f, 0.15f, 0.1f) : new Color(0.55f, 0.3f, 0.2f));
            }
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}

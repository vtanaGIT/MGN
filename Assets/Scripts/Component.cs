using UnityEngine;

public class Component : MonoBehaviour
{
    public string type;

    // элементы монстра (например Plant, Water). Если пусто, элементом считается type
    [SerializeField] private string[] elements;
    public string[] Elements => (elements != null && elements.Length > 0)
        ? elements
        : (string.IsNullOrEmpty(type) ? new string[0] : new[] { type });

    [SerializeField, Min(1)] private int maxLevel = 5;
    [SerializeField] private int[] xpForLevel = { 100, 250, 500, 1000 };
    [SerializeField, Min(0)] private int xp;

    public int Xp => xp;

    // прогресс до следующего уровня от 0 до 1 (на максимальном уровне - 1)
    public float LevelProgress
    {
        get
        {
            int level = Level;
            if (level >= maxLevel) return 1f;
            int from = level == 1 ? 0 : xpForLevel[level - 2];
            int to = xpForLevel[level - 1];
            return Mathf.Clamp01((xp - from) / (float)Mathf.Max(1, to - from));
        }
    }

    private void Awake()
    {
        if (!TryGetComponent<XpBar>(out _)) gameObject.AddComponent<XpBar>();
    }
    public int MaxLevel => maxLevel;

    public int Level
    {
        get
        {
            int level = 1;
            while (level < maxLevel && level - 1 < xpForLevel.Length && xp >= xpForLevel[level - 1])
                level++;
            return level;
        }
    }

    // возвращает true, если уровень повысился
    public bool AddXp(int amount)
    {
        if (amount <= 0) return false;
        int oldLevel = Level;
        xp += amount;
        return Level > oldLevel;
    }

    private void OnValidate()
    {
        int count = Mathf.Max(0, maxLevel - 1);
        if (xpForLevel == null) xpForLevel = new int[0];
        if (xpForLevel.Length != count) System.Array.Resize(ref xpForLevel, count);

        // каждый следующий порог должен быть больше предыдущего
        int previous = 0;
        for (int i = 0; i < count; i++)
        {
            if (xpForLevel[i] <= previous) xpForLevel[i] = previous + 100;
            previous = xpForLevel[i];
        }
    }

    public bool Combine(Component other)
    {
        string s = "";
        if((type == "Plant" && other.type == "Stone") || (type == "Stone" && other.type == "Plant")){
            s = "Components/PlantStone";
        }
        else { return false; }

        Drag2D mine = GetComponent<Drag2D>();
        Ground slot = other.GetComponent<Drag2D>().targetSlot;

        GameObject prefab = Resources.Load<GameObject>(s);
        Drag2D result = Instantiate(prefab, other.transform.position, transform.rotation).GetComponent<Drag2D>();
        result.Planting = false;

        if (mine.targetSlot != null) mine.targetSlot.occupant = null; // освобождаем свою клетку
        result.PlaceOn(slot);                                         // занимаем клетку партнёра

        Destroy(other.gameObject);
        Destroy(gameObject);
        return true;
    }
}

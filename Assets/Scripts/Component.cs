using UnityEngine;

public class Component : MonoBehaviour
{
    public string type;

    [SerializeField, Min(1)] private int maxLevel = 5;
    // сколько ВСЕГО опыта нужно для уровней 2, 3, 4...
    [SerializeField] private int[] xpForLevel = { 100, 250, 500, 1000 };
    [SerializeField, Min(0)] private int xp;

    public int Xp => xp;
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
        bool match = (type == "Plant" && other.type == "Stone") ||
                     (type == "Stone" && other.type == "Plant");
        if (!match) return false;

        Drag2D mine = GetComponent<Drag2D>();
        Ground slot = other.GetComponent<Drag2D>().targetSlot;

        GameObject prefab = Resources.Load<GameObject>("Components/PlantStone");
        Drag2D result = Instantiate(prefab, other.transform.position, transform.rotation).GetComponent<Drag2D>();
        result.Planting = false;

        if (mine.targetSlot != null) mine.targetSlot.occupant = null; // освобождаем свою клетку
        result.PlaceOn(slot);                                         // занимаем клетку партнёра

        Destroy(other.gameObject);
        Destroy(gameObject);
        return true;
    }
}

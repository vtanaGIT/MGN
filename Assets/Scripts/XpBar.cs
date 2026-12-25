using UnityEngine;

// Полоска опыта над монстром: показывает прогресс до следующего уровня.
// Рисуется отдельным объектом (не ребёнком), поэтому масштаб монстра на неё не влияет.
public class XpBar : MonoBehaviour
{
    private const float Width = 1.2f;
    private const float Height = 0.14f;
    private const float Gap = 0.1f;   // зазор между монстром и полоской

    private Component monster;
    private Drag2D drag;
    private Collider2D col;
    private GameObject root;
    private Transform fill;
    private SpriteRenderer fillRenderer;
    private TextMesh levelText;
    private int shownLevel = -1;

    private static Sprite centered, leftAligned;

    private void Start()
    {
        monster = GetComponent<Component>();
        drag = GetComponent<Drag2D>();
        col = GetComponent<Collider2D>();

        if (centered == null)
        {
            centered = MakeSprite(new Vector2(0.5f, 0.5f));
            leftAligned = MakeSprite(new Vector2(0f, 0.5f));
        }

        root = new GameObject("XpBar_" + name);
        root.transform.localScale = Vector3.one;

        SpriteRenderer back = NewPart("Back", centered, new Color(0.08f, 0.08f, 0.08f, 0.85f), 50);
        back.transform.localScale = new Vector3(Width + 0.06f, Height + 0.06f, 1f);

        fillRenderer = NewPart("Fill", leftAligned, new Color(0.3f, 0.85f, 0.35f), 51);
        fill = fillRenderer.transform;
        fill.localPosition = new Vector3(-Width / 2, 0f, 0f);

        // номер уровня слева от полоски
        GameObject textObject = new GameObject("Level");
        textObject.transform.SetParent(root.transform, false);
        textObject.transform.localPosition = new Vector3(-Width / 2 - 0.1f, 0f, 0f);
        levelText = textObject.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        levelText.font = font;
        levelText.fontSize = 64;
        levelText.characterSize = 0.05f;
        levelText.fontStyle = FontStyle.Bold;
        levelText.anchor = TextAnchor.MiddleRight;
        levelText.alignment = TextAlignment.Right;
        levelText.color = Color.white;
        MeshRenderer textRenderer = textObject.GetComponent<MeshRenderer>();
        textRenderer.sharedMaterial = font.material;
        textRenderer.sortingOrder = 52;
    }

    private void LateUpdate()
    {
        if (root == null) return;

        // пока монстра выбирают из инвентаря, полоска не нужна
        bool visible = drag == null || (!drag.Planting && !drag.hidden);
        root.SetActive(visible);
        if (!visible) return;

        Vector3 pos = transform.position;
        if (col != null) pos = new Vector3(col.bounds.center.x, col.bounds.max.y, pos.z);
        root.transform.position = pos + new Vector3(0f, Gap + Height / 2, 0f);

        float progress = monster.LevelProgress;

        if (monster.Level != shownLevel)
        {
            shownLevel = monster.Level;
            levelText.text = shownLevel.ToString();
        }
        fill.localScale = new Vector3(Width * progress, Height, 1f);
        fillRenderer.color = progress >= 1f && monster.Level >= monster.MaxLevel
            ? new Color(1f, 0.8f, 0.2f)   // максимальный уровень
            : new Color(0.3f, 0.85f, 0.35f);
    }

    private void OnDestroy()
    {
        if (root != null) Destroy(root);
    }

    private SpriteRenderer NewPart(string partName, Sprite sprite, Color color, int order)
    {
        GameObject go = new GameObject(partName);
        go.transform.SetParent(root.transform, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        return sr;
    }

    private static Sprite MakeSprite(Vector2 pivot)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 1, 1), pivot, 1f); // 1 пиксель = 1 единица
    }
}

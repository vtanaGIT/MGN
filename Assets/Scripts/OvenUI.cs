using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Меню печки: показывается справа от печки и едет за ней, список еды открыт сразу.
// Рецепты разбиты на разделы, закрытые рецепты открываются за деньги.
// Создаётся из кода, рисуется ниже остальных интерфейсов.
public class OvenUI : MonoBehaviour
{
    private static OvenUI instance;

    private const float Width = 480f;
    private const float Margin = 12f;

    private static readonly Color normalColor = new Color(0.3f, 0.3f, 0.3f);
    private static readonly Color lockedColor = new Color(0.28f, 0.2f, 0.2f);
    private static readonly Color selectedColor = new Color(0.25f, 0.5f, 0.3f);

    private Oven oven;
    private int selected = -1;
    private string message = "";

    private Canvas canvas;
    private RectTransform panel;
    private Image[] recipeImages = new Image[0];
    private Button[] recipeButtons = new Button[0];
    private Text info, startLabel;
    private Button startButton;
    private Font font;

    public static void Open(Oven oven)
    {
        if (instance == null) instance = new GameObject("OvenUI").AddComponent<OvenUI>();
        instance.Show(oven);
    }

    private void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        if (EventSystem.current == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -100; // ниже всех остальных интерфейсов (у них 0)
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();

        panel = MakeImage("Panel", transform, new Color(0.12f, 0.12f, 0.12f, 0.95f), Vector2.zero, new Vector2(Width, 300));
        panel.anchorMin = panel.anchorMax = Vector2.zero; // позиция считается от левого нижнего угла
        panel.pivot = new Vector2(0f, 0.5f);              // левый край панели рядом с печкой
        panel.gameObject.SetActive(false);
    }

    private void Show(Oven target)
    {
        oven = target;
        selected = -1;
        message = "";
        Build();
        panel.gameObject.SetActive(true);
        Reposition();
    }

    private void Close()
    {
        panel.gameObject.SetActive(false);
        oven = null;
    }

    private static int CountIn(Oven.Recipe[] recipes, int section)
    {
        int count = 0;
        foreach (Oven.Recipe r in recipes) if (r.section == section) count++;
        return count;
    }

    // собираем содержимое панели под текущие рецепты и их разделы
    private void Build()
    {
        foreach (Transform child in panel) Destroy(child.gameObject);

        Oven.Recipe[] recipes = oven.recipes ?? new Oven.Recipe[0];
        int sections = oven.SectionCount;
        const float pad = 16f, rowH = 46f, headerH = 30f, noteH = 44f, infoH = 96f, startH = 52f, closeH = 40f, titleH = 40f, gap = 8f;

        // высота списка: у каждого непустого раздела заголовок и либо рецепты, либо заметка о закрытом разделе
        float listH = 0f;
        for (int s = 1; s <= sections; s++)
        {
            int count = CountIn(recipes, s);
            if (count == 0) continue;
            listH += headerH + (oven.IsSectionOpen(s) ? count * rowH : noteH);
        }

        float height = pad + titleH + gap + listH + gap + infoH + gap + startH + gap + closeH + pad;
        panel.sizeDelta = new Vector2(Width, height);

        float inner = Width - pad * 2;
        float y = height / 2 - pad; // верхняя граница свободного места, считаем от центра панели

        MakeText("Title", panel, "Печка", 30, new Vector2(0, y - titleH / 2), new Vector2(inner, titleH));
        y -= titleH + gap;

        recipeImages = new Image[recipes.Length];
        recipeButtons = new Button[recipes.Length];

        for (int s = 1; s <= sections; s++)
        {
            if (CountIn(recipes, s) == 0) continue;

            MakeText("Header" + s, panel, "Раздел " + s, 22, new Vector2(0, y - headerH / 2), new Vector2(inner, headerH));
            y -= headerH;

            if (!oven.IsSectionOpen(s))
            {
                Text note = MakeText("Locked" + s, panel, "Откроется, когда в предыдущем разделе всё будет куплено", 20,
                    new Vector2(0, y - noteH / 2), new Vector2(inner, noteH));
                note.color = new Color(0.7f, 0.7f, 0.7f);
                y -= noteH;
                continue;
            }

            for (int i = 0; i < recipes.Length; i++)
            {
                if (recipes[i].section != s) continue;

                int index = i; // копия для лямбды
                Oven.Recipe r = recipes[i];
                string label = oven.IsUnlocked(r)
                    ? r.title + "  |  " + r.price + " монет  |  " + r.seconds + " с"
                    : r.title + "  |  закрыто, открыть за " + r.unlockPrice;

                recipeButtons[i] = MakeButton("Recipe" + i, panel, label, new Vector2(0, y - rowH / 2 + 2), new Vector2(inner, rowH - 4), () =>
                {
                    selected = index;
                    message = "";
                });
                recipeImages[i] = recipeButtons[i].GetComponent<Image>();
                y -= rowH;
            }
        }
        y -= gap;

        info = MakeText("Info", panel, "", 24, new Vector2(0, y - infoH / 2), new Vector2(inner, infoH));
        y -= infoH + gap;

        startButton = MakeButton("Start", panel, "Готовить", new Vector2(0, y - startH / 2), new Vector2(300, startH), OnStartClicked);
        startLabel = startButton.GetComponentInChildren<Text>();
        y -= startH + gap;

        MakeButton("Close", panel, "Закрыть", new Vector2(0, y - closeH / 2), new Vector2(200, closeH), Close);
    }

    // для закрытого рецепта кнопка покупает его, для открытого запускает готовку
    private void OnStartClicked()
    {
        if (selected < 0) return;

        if (!oven.IsUnlocked(oven.recipes[selected]))
        {
            message = oven.Unlock(selected) ?? "";
            if (message == "") Build(); // мог открыться следующий раздел
        }
        else
        {
            message = oven.StartCooking(selected) ?? "";
        }
    }

    private void Update()
    {
        if (!panel.gameObject.activeSelf) return;
        if (oven == null) { Close(); return; }

        bool busy = oven.Busy;
        Oven.Recipe[] recipes = oven.recipes ?? new Oven.Recipe[0];

        // подсветка: во время готовки - то, что готовится, иначе - выбранное
        for (int i = 0; i < recipeButtons.Length; i++)
        {
            if (recipeButtons[i] == null) continue;
            bool shown = busy ? recipes[i] == oven.Current : i == selected;
            recipeImages[i].color = shown ? selectedColor : (oven.IsUnlocked(recipes[i]) ? normalColor : lockedColor);
            recipeButtons[i].interactable = !busy;
        }

        bool locked = selected >= 0 && !oven.IsUnlocked(recipes[selected]);
        startLabel.text = locked ? "Открыть за " + recipes[selected].unlockPrice : "Готовить";
        startButton.interactable = !busy && selected >= 0;

        if (busy)
        {
            if (oven.IsReady)
                info.text = "Готово!\nИнвентарь полон, освободи место";
            else
            {
                int s = Mathf.CeilToInt(oven.TimeLeft);
                info.text = "Готовится: " + oven.Current.title + "\nОсталось: " + (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
            }
        }
        else
        {
            if (selected < 0)
                info.text = "Выбери, что приготовить";
            else if (locked)
                info.text = recipes[selected].title + "\nРецепт закрыт, открыть: " + recipes[selected].unlockPrice + " монет";
            else
                info.text = "Цена: " + recipes[selected].price + " монет\nВремя: " + recipes[selected].seconds + " с";
            if (message != "") info.text += "\n" + message;
        }
    }

    // двигаем панель после того, как печка (возможно) сдвинулась
    private void LateUpdate()
    {
        if (panel.gameObject.activeSelf && oven != null) Reposition();
    }

    private void Reposition()
    {
        Camera cam = Camera.main;
        Collider2D col = oven.GetComponent<Collider2D>();
        Vector3 pos = oven.transform.position;
        Vector3 right = col != null ? new Vector3(col.bounds.max.x, col.bounds.center.y, pos.z) : pos;
        Vector3 left = col != null ? new Vector3(col.bounds.min.x, col.bounds.center.y, pos.z) : pos;

        Vector3 rightScreen = cam.WorldToScreenPoint(right);
        Vector3 leftScreen = cam.WorldToScreenPoint(left);

        float scale = canvas.scaleFactor;
        float panelW = Width * scale;
        float panelH = panel.sizeDelta.y * scale;

        float x = rightScreen.x + Margin * scale;
        if (x + panelW > Screen.width) x = leftScreen.x - Margin * scale - panelW; // справа не хватает места - слева
        x = Mathf.Max(0f, x);
        float y = Mathf.Clamp(rightScreen.y, panelH / 2, Mathf.Max(panelH / 2, Screen.height - panelH / 2));

        panel.anchoredPosition = new Vector2(x, y) / scale;
    }

    // ---------- создание UI из кода ----------

    private RectTransform MakeImage(string name, Transform parent, Color color, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    private Text MakeText(string name, Transform parent, string content, int fontSize, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        Text text = go.GetComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return text;
    }

    private Button MakeButton(string name, Transform parent, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
    {
        RectTransform rt = MakeImage(name, parent, normalColor, pos, size);
        Button button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = rt.GetComponent<Image>();
        button.onClick.AddListener(onClick);
        MakeText("Label", rt, label, 22, Vector2.zero, size);
        return button;
    }
}

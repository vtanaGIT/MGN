using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Меню питомника: показывается справа от питомника и едет за ним.
// В списке подходящие монстры; выбираешь двух и запускаешь разведение.
// Создаётся из кода, рисуется ниже остальных интерфейсов.
public class NurseryUI : MonoBehaviour
{
    private static NurseryUI instance;

    private const float Width = 480f;
    private const float Margin = 12f;
    private const int MaxRows = 8;

    private static readonly Color normalColor = new Color(0.3f, 0.3f, 0.3f);
    private static readonly Color selectedColor = new Color(0.25f, 0.5f, 0.3f);

    private Nursery nursery;
    private Component first, second;
    private string message = "";

    private Canvas canvas;
    private RectTransform panel;
    private Text info;
    private Button startButton;
    private Font font;

    private readonly List<Component> candidates = new List<Component>();
    private Image[] rowImages = new Image[0];
    private bool builtBusy;
    private float refreshTimer;

    public static void Open(Nursery nursery)
    {
        if (instance == null) instance = new GameObject("NurseryUI").AddComponent<NurseryUI>();
        instance.Show(nursery);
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
        panel.pivot = new Vector2(0f, 0.5f);              // левый край панели рядом с питомником
        panel.gameObject.SetActive(false);
    }

    private void Show(Nursery target)
    {
        nursery = target;
        first = second = null;
        message = "";
        Build();
        panel.gameObject.SetActive(true);
        Reposition();
    }

    private void Close()
    {
        panel.gameObject.SetActive(false);
        nursery = null;
    }

    private static string Label(Component monster)
    {
        return string.Join(" + ", monster.Elements) + "  |  ур. " + monster.Level;
    }

    // подходящие монстры на карте, в стабильном порядке
    private void Collect(List<Component> into)
    {
        into.Clear();
        foreach (Component monster in FindObjectsByType<Component>(FindObjectsSortMode.None))
            if (nursery.IsEligible(monster)) into.Add(monster);
        into.Sort((a, b) =>
        {
            int byLabel = string.CompareOrdinal(Label(a), Label(b));
            return byLabel != 0 ? byLabel : a.GetInstanceID().CompareTo(b.GetInstanceID());
        });
    }

    private void Build()
    {
        foreach (Transform child in panel) Destroy(child.gameObject);

        bool busy = nursery.Busy;
        builtBusy = busy;
        Collect(candidates);
        if (!candidates.Contains(first)) first = null;
        if (!candidates.Contains(second)) second = null;

        const float pad = 16f, titleH = 40f, slotsH = 64f, headerH = 28f, rowH = 42f, noteH = 44f,
                    infoH = 96f, startH = 52f, closeH = 40f, gap = 8f;

        int rows = Mathf.Min(candidates.Count, MaxRows);
        float height = pad + titleH + gap;
        if (!busy) height += slotsH + gap + headerH + (rows > 0 ? rows * rowH : noteH) + gap;
        height += infoH + gap;
        if (!busy) height += startH + gap;
        height += closeH + pad;
        panel.sizeDelta = new Vector2(Width, height);

        float inner = Width - pad * 2;
        float y = height / 2 - pad; // верхняя граница свободного места, считаем от центра панели

        MakeText("Title", panel, "Питомник", 30, new Vector2(0, y - titleH / 2), new Vector2(inner, titleH));
        y -= titleH + gap;

        rowImages = new Image[0];
        startButton = null;

        if (!busy)
        {
            Text slots = MakeText("Slots", panel, "", 22, new Vector2(0, y - slotsH / 2), new Vector2(inner, slotsH));
            slots.name = "Slots";
            slots.text = SlotsText();
            y -= slotsH + gap;

            MakeText("ListHeader", panel, "Подходящие монстры", 22, new Vector2(0, y - headerH / 2), new Vector2(inner, headerH));
            y -= headerH;

            if (rows == 0)
            {
                Text note = MakeText("None", panel, "Нет монстров " + nursery.RequiredLevel + " уровня", 20,
                    new Vector2(0, y - noteH / 2), new Vector2(inner, noteH));
                note.color = new Color(0.7f, 0.7f, 0.7f);
                y -= noteH;
            }

            rowImages = new Image[rows];
            for (int i = 0; i < rows; i++)
            {
                Component monster = candidates[i];
                Button row = MakeButton("Row" + i, panel, Label(monster), new Vector2(0, y - rowH / 2 + 2), new Vector2(inner, rowH - 4), () => Toggle(monster));
                rowImages[i] = row.GetComponent<Image>();
                y -= rowH;
            }
            y -= gap;
        }

        info = MakeText("Info", panel, "", 22, new Vector2(0, y - infoH / 2), new Vector2(inner, infoH));
        y -= infoH + gap;

        if (!busy)
        {
            startButton = MakeButton("Start", panel, "Начать разведение", new Vector2(0, y - startH / 2), new Vector2(340, startH), OnStartClicked);
            y -= startH + gap;
        }

        MakeButton("Close", panel, "Закрыть", new Vector2(0, y - closeH / 2), new Vector2(200, closeH), Close);
    }

    private string SlotsText()
    {
        return "Монстр 1: " + (first != null ? Label(first) : "не выбран") +
               "\nМонстр 2: " + (second != null ? Label(second) : "не выбран");
    }

    private void Toggle(Component monster)
    {
        if (monster == first) first = null;
        else if (monster == second) second = null;
        else if (first == null) first = monster;
        else if (second == null) second = monster;
        else second = monster; // оба заняты - заменяем второго
        message = "";
        Build(); // обновить подписи слотов
    }

    private void OnStartClicked()
    {
        message = nursery.StartBreeding(first, second) ?? "";
        if (message == "")
        {
            first = second = null;
            Build(); // питомник стал занят
        }
    }

    private void Update()
    {
        if (!panel.gameObject.activeSelf) return;
        if (nursery == null) { Close(); return; }

        // раз в полсекунды проверяем, не изменился ли список подходящих монстров или занятость питомника
        refreshTimer -= Time.deltaTime;
        if (refreshTimer <= 0f)
        {
            refreshTimer = 0.5f;
            List<Component> now = new List<Component>();
            Collect(now);
            bool changed = nursery.Busy != builtBusy || now.Count != candidates.Count;
            for (int i = 0; !changed && i < now.Count; i++) changed = now[i] != candidates[i];
            if (changed) Build();
        }

        bool busy = nursery.Busy;

        for (int i = 0; i < rowImages.Length; i++)
        {
            bool selected = candidates[i] == first || candidates[i] == second;
            rowImages[i].color = selected ? selectedColor : normalColor;
        }

        if (busy)
        {
            info.text = BusyText();
            return;
        }

        string pairError = nursery.CheckPair(first, second);
        if (startButton != null) startButton.interactable = pairError == null;

        if (first == null || second == null)
            info.text = "Выбери двух монстров " + nursery.RequiredLevel + " уровня\nс разными элементами";
        else if (pairError != null)
            info.text = pairError;
        else
            info.text = "Разведение: " + nursery.BreedSeconds + " с\nКаждый элемент передаётся с шансом " + nursery.InheritPercent + "%";

        if (message != "") info.text += "\n" + message;
    }

    private string BusyText()
    {
        if (nursery.Current == Nursery.State.Walking) return "Монстры идут в питомник...";
        if (nursery.Current == Nursery.State.Breeding)
        {
            int s = Mathf.CeilToInt(nursery.TimeLeft);
            return "Идёт разведение\nОсталось: " + (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }
        if (nursery.EggWaiting) return "Яйцо готово!\nИнвентарь полон, освободи место";
        return "Монстры возвращаются...";
    }

    // двигаем панель после того, как питомник (возможно) сдвинулся
    private void LateUpdate()
    {
        if (panel.gameObject.activeSelf && nursery != null) Reposition();
    }

    private void Reposition()
    {
        Camera cam = Camera.main;
        Collider2D col = nursery.GetComponent<Collider2D>();
        Vector3 pos = nursery.transform.position;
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

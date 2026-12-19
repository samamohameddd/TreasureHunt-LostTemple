using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Small helper that creates uGUI elements from code, so menus never have "missing reference" problems.
/// Used by UIManager (in-game UI) and MainMenuManager.
/// </summary>
public static class UIBuilder
{
    public static readonly Color Gold = new Color(1f, 0.82f, 0.25f, 1f);
    public static readonly Color Turquoise = new Color(0.3f, 0.95f, 0.95f, 1f);
    public static readonly Color PanelDark = new Color(0.05f, 0.06f, 0.09f, 0.75f);

    private static Font font;

    public static Font GetFont()
    {
        if (font == null)
            font = Font.CreateDynamicFontFromOSFont(new string[] { "Segoe UI", "Arial", "Helvetica" }, 32);
        return font;
    }

    public static Canvas CreateCanvas(string name, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    /// <summary>Buttons need an EventSystem in the scene.</summary>
    public static void EnsureEventSystem()
    {
        if (EventSystem.current != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    public static void SetRect(RectTransform rt, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = oMin;
        rt.offsetMax = oMax;
    }

    public static RectTransform Panel(Transform parent, string name, Color color,
        Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        SetRect(rt, aMin, aMax, oMin, oMax);
        Image img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return rt;
    }

    public static Text Label(Transform parent, string text, int size, Color color, TextAnchor anchor,
        Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax, bool outline = true)
    {
        GameObject go = new GameObject("Label", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        SetRect(go.GetComponent<RectTransform>(), aMin, aMax, oMin, oMax);
        Text t = go.GetComponent<Text>();
        t.font = GetFont();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = anchor;
        t.fontStyle = FontStyle.Bold;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        if (outline)
        {
            Outline o = go.AddComponent<Outline>();
            o.effectColor = new Color(0f, 0f, 0f, 0.85f);
            o.effectDistance = new Vector2(2f, -2f);
        }
        return t;
    }

    /// <summary>Centered button. anchoredPos is relative to the parent's center.</summary>
    public static Button MakeButton(Transform parent, string label, Vector2 anchoredPos, Vector2 size, UnityAction onClick)
    {
        GameObject go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = go.GetComponent<Image>();
        img.color = Color.white;
        Button btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.25f, 0.17f, 0.08f, 0.95f);
        colors.highlightedColor = new Color(0.75f, 0.55f, 0.15f, 1f);
        colors.pressedColor = new Color(0.45f, 0.3f, 0.08f, 1f);
        colors.selectedColor = colors.normalColor;
        colors.fadeDuration = 0.1f;
        btn.colors = colors;
        btn.onClick.AddListener(onClick);

        Label(go.transform, label, 34, Gold, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        return btn;
    }
}

/// <summary>Fades a CanvasGroup in/out (works while the game is paused) with an optional "pop" scale.</summary>
public class UIFade : MonoBehaviour
{
    public float speed = 4f;
    public Transform popTransform;   // optional: scaled from 0.7 to 1 when shown

    private CanvasGroup group;
    private float target;

    private void EnsureGroup()
    {
        if (group == null)
        {
            group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        }
    }

    public void Init(bool visible)
    {
        EnsureGroup();
        target = visible ? 1f : 0f;
        group.alpha = target;
        group.interactable = visible;
        group.blocksRaycasts = visible;
    }

    public void Show()
    {
        EnsureGroup();
        target = 1f;
        group.interactable = true;
        group.blocksRaycasts = true;
        if (popTransform != null) popTransform.localScale = Vector3.one * 0.7f;
    }

    public void Hide()
    {
        EnsureGroup();
        target = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
    }

    void Update()
    {
        EnsureGroup();
        group.alpha = Mathf.MoveTowards(group.alpha, target, speed * Time.unscaledDeltaTime);
        if (popTransform != null && target > 0f)
            popTransform.localScale = Vector3.Lerp(popTransform.localScale, Vector3.one, 10f * Time.unscaledDeltaTime);
    }
}

/// <summary>Full-screen black overlay: fades in at scene start, fades out before loading a new scene.</summary>
public class ScreenFader : MonoBehaviour
{
    private Image image;
    private float target;
    private string pendingScene;

    public static ScreenFader Create(Canvas canvas)
    {
        RectTransform rt = UIBuilder.Panel(canvas.transform, "ScreenFader", Color.black,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        ScreenFader fader = rt.gameObject.AddComponent<ScreenFader>();
        fader.image = rt.GetComponent<Image>();
        fader.image.color = Color.black;   // start black, fade to transparent
        fader.target = 0f;
        return fader;
    }

    public void FadeOutAndLoad(string sceneName)
    {
        pendingScene = sceneName;
        target = 1f;
        image.raycastTarget = true;
    }

    void Update()
    {
        Color c = image.color;
        c.a = Mathf.MoveTowards(c.a, target, 2.5f * Time.unscaledDeltaTime);
        image.color = c;
        if (pendingScene != null && c.a >= 1f)
        {
            string scene = pendingScene;
            pendingScene = null;
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene);
        }
    }
}

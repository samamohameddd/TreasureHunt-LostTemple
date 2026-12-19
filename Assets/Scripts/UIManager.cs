using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds and updates the whole in-game UI: HUD (counter, timer, objective, messages, compass),
/// controls guide, intro text, pause menu, win screen and lose screen.
/// ATTACH TO: UIManager object in the Game scene. No references needed - everything is created in Awake.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private Text counterText, timerText, objectiveText, messageText, promptText, compassLabel, winTimeText, loseInfoText;
    private RectTransform arrowRect;
    private UIFade controlsFade, introFade, pauseFade, winFade, loseFade;
    private ScreenFader fader;
    private float messageTimer, controlsTimer, counterPunch;

    void Awake()
    {
        Instance = this;
        Build();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------------------------------------------------------------- building
    private void Build()
    {
        Canvas canvas = UIBuilder.CreateCanvas("GameCanvas", 10);
        UIBuilder.EnsureEventSystem();
        Transform c = canvas.transform;
        Vector2 zero = Vector2.zero, one = Vector2.one;
        Vector2 topLeft = new Vector2(0f, 1f), topCenter = new Vector2(0.5f, 1f), topRight = new Vector2(1f, 1f);
        Vector2 botCenter = new Vector2(0.5f, 0f), botRight = new Vector2(1f, 0f), midLeft = new Vector2(0f, 0.5f);

        // --- Crystal counter (top-left)
        RectTransform counterPanel = UIBuilder.Panel(c, "CounterPanel", UIBuilder.PanelDark, topLeft, topLeft, new Vector2(30, -110), new Vector2(430, -30));
        counterText = UIBuilder.Label(counterPanel, "Crystals: 0 / 5", 42, UIBuilder.Gold, TextAnchor.MiddleCenter, zero, one, zero, zero);
        objectiveText = UIBuilder.Label(c, "", 28, Color.white, TextAnchor.UpperLeft, topLeft, topLeft, new Vector2(34, -200), new Vector2(800, -120));

        // --- Timer (top-center)
        RectTransform timerPanel = UIBuilder.Panel(c, "TimerPanel", UIBuilder.PanelDark, topCenter, topCenter, new Vector2(-110, -100), new Vector2(110, -30));
        timerText = UIBuilder.Label(timerPanel, "05:00", 46, Color.white, TextAnchor.MiddleCenter, zero, one, zero, zero);

        // --- Compass (top-right): arrow rotates toward the nearest crystal (or the gate / portal)
        RectTransform compassPanel = UIBuilder.Panel(c, "CompassPanel", UIBuilder.PanelDark, topRight, topRight, new Vector2(-290, -200), new Vector2(-30, -30));
        Text arrow = UIBuilder.Label(compassPanel, "\u25B2", 64, UIBuilder.Turquoise, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-50, -25), new Vector2(50, 75));
        arrowRect = arrow.GetComponent<RectTransform>();
        compassLabel = UIBuilder.Label(compassPanel, "", 24, Color.white, TextAnchor.LowerCenter, zero, new Vector2(1f, 0f), new Vector2(5, 8), new Vector2(-5, 50));

        // --- Messages / prompt / hints
        messageText = UIBuilder.Label(c, "", 40, UIBuilder.Gold, TextAnchor.MiddleCenter, topCenter, topCenter, new Vector2(-750, -300), new Vector2(750, -190));
        promptText = UIBuilder.Label(c, "", 34, Color.white, TextAnchor.MiddleCenter, botCenter, botCenter, new Vector2(-500, 130), new Vector2(500, 190));
        UIBuilder.Label(c, "ESC - Pause", 24, Color.white, TextAnchor.LowerRight, botRight, botRight, new Vector2(-420, 20), new Vector2(-25, 60));

        // --- Controls guide (shown for a few seconds when play starts)
        RectTransform controls = UIBuilder.Panel(c, "ControlsGuide", UIBuilder.PanelDark, midLeft, midLeft, new Vector2(30, -170), new Vector2(560, 170));
        UIBuilder.Label(controls, "CONTROLS", 38, UIBuilder.Gold, TextAnchor.UpperLeft, zero, one, new Vector2(25, 0), new Vector2(-10, -15));
        UIBuilder.Label(controls, "\nW A S D  -  Move\nMouse  -  Look around\nSpace  -  Jump\nE  -  Interact / Collect\nESC  -  Pause", 32, Color.white,
            TextAnchor.UpperLeft, zero, one, new Vector2(25, 10), new Vector2(-10, -45));
        controlsFade = controls.gameObject.AddComponent<UIFade>();
        controlsFade.Init(false);

        // --- Intro text (during the cinematic camera)
        RectTransform intro = UIBuilder.Panel(c, "IntroPanel", UIBuilder.PanelDark, new Vector2(0.1f, 0f), new Vector2(0.9f, 0f), new Vector2(0, 60), new Vector2(0, 290));
        UIBuilder.Label(intro, "THE LOST TEMPLE", 52, UIBuilder.Gold, TextAnchor.UpperCenter, zero, one, new Vector2(20, 0), new Vector2(-20, -15));
        UIBuilder.Label(intro, "\nFive magical golden crystals are hidden around this ancient temple. Find them all before time runs out, unlock the temple gate, and step into the glowing portal.",
            32, Color.white, TextAnchor.UpperCenter, zero, one, new Vector2(40, 10), new Vector2(-40, -55));
        introFade = intro.gameObject.AddComponent<UIFade>();
        introFade.Init(false);

        // --- Pause menu
        RectTransform pauseCard = CreateOverlay(c, "PauseMenu", "PAUSED", UIBuilder.Gold, false, out pauseFade);
        UIBuilder.MakeButton(pauseCard, "Resume", new Vector2(0, 60), new Vector2(400, 80), OnResume);
        UIBuilder.MakeButton(pauseCard, "Restart", new Vector2(0, -50), new Vector2(400, 80), OnRestart);
        UIBuilder.MakeButton(pauseCard, "Main Menu", new Vector2(0, -160), new Vector2(400, 80), OnMainMenu);

        // --- Win screen
        RectTransform winCard = CreateOverlay(c, "WinScreen", "CONGRATULATIONS!", UIBuilder.Turquoise, true, out winFade);
        UIBuilder.Label(winCard, "You collected all five crystals\nand entered the Lost Temple's portal!", 34, Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-340, 70), new Vector2(340, 180));
        winTimeText = UIBuilder.Label(winCard, "", 40, UIBuilder.Gold, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-340, -20), new Vector2(340, 60));
        UIBuilder.MakeButton(winCard, "Play Again", new Vector2(0, -110), new Vector2(400, 80), OnRestart);
        UIBuilder.MakeButton(winCard, "Main Menu", new Vector2(0, -215), new Vector2(400, 80), OnMainMenu);

        // --- Lose screen
        RectTransform loseCard = CreateOverlay(c, "LoseScreen", "GAME OVER", new Color(1f, 0.35f, 0.3f), true, out loseFade);
        UIBuilder.Label(loseCard, "The temple sealed itself.\nTime ran out!", 36, Color.white, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-340, 60), new Vector2(340, 180));
        loseInfoText = UIBuilder.Label(loseCard, "", 36, UIBuilder.Gold, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-340, -20), new Vector2(340, 50));
        UIBuilder.MakeButton(loseCard, "Restart", new Vector2(0, -110), new Vector2(400, 80), OnRestart);
        UIBuilder.MakeButton(loseCard, "Main Menu", new Vector2(0, -215), new Vector2(400, 80), OnMainMenu);

        // --- Fade overlay must be created last so it draws on top
        fader = ScreenFader.Create(canvas);
    }

    private RectTransform CreateOverlay(Transform canvas, string name, string title, Color titleColor, bool pop, out UIFade fade)
    {
        RectTransform dim = UIBuilder.Panel(canvas, name, new Color(0f, 0f, 0f, 0.65f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        RectTransform card = UIBuilder.Panel(dim, "Card", new Color(0.09f, 0.1f, 0.14f, 0.96f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-380, -330), new Vector2(380, 330));
        UIBuilder.Label(card, title, 60, titleColor, TextAnchor.UpperCenter, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -120), new Vector2(-20, -25));
        fade = dim.gameObject.AddComponent<UIFade>();
        fade.Init(false);
        if (pop) fade.popTransform = card;
        return card;
    }

    // ---------------------------------------------------------------- button callbacks
    private void OnResume() { if (GameManager.Instance != null) GameManager.Instance.ResumeGame(); }
    private void OnRestart() { if (GameManager.Instance != null) GameManager.Instance.RestartGame(); }
    private void OnMainMenu() { if (GameManager.Instance != null) GameManager.Instance.LoadMainMenu(); }

    // ---------------------------------------------------------------- public API used by other scripts
    public void SetCounter(int collected, int total)
    {
        counterText.text = "Crystals: " + collected + " / " + total;
        counterPunch = 1f;
    }

    public void SetObjective(string text) { objectiveText.text = text; }
    public void SetPrompt(string text) { promptText.text = text; }

    public void ShowMessage(string text, float seconds)
    {
        messageText.text = text;
        messageTimer = seconds;
    }

    public void ShowIntro(bool show) { if (show) introFade.Show(); else introFade.Hide(); }
    public void ShowControls() { controlsFade.Show(); controlsTimer = 12f; }
    public void ShowPause(bool show) { if (show) pauseFade.Show(); else pauseFade.Hide(); }

    public void ShowWin(float seconds, int collected, int total)
    {
        winTimeText.text = "Completion time: " + FormatTime(seconds);
        winFade.Show();
    }

    public void ShowLose(int collected, int total)
    {
        loseInfoText.text = "Crystals collected: " + collected + " / " + total;
        loseFade.Show();
    }

    public void FadeAndLoad(string sceneName) { fader.FadeOutAndLoad(sceneName); }

    // ---------------------------------------------------------------- per-frame updates
    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        // Timer
        timerText.text = FormatTime(gm.TimeRemaining);
        timerText.color = (gm.TimeRemaining < 30f && !gm.AllCollected) ? new Color(1f, 0.35f, 0.3f) : Color.white;

        // Notification message fades out
        if (messageTimer > 0f)
        {
            messageTimer -= Time.unscaledDeltaTime;
            Color mc = messageText.color;
            mc.a = Mathf.Clamp01(messageTimer / 0.5f);
            messageText.color = mc;
            if (messageTimer <= 0f) messageText.text = "";
        }
        else
        {
            Color mc = messageText.color;
            mc.a = 1f;
            messageText.color = mc;
        }

        // Controls guide hides itself
        if (controlsTimer > 0f)
        {
            controlsTimer -= Time.deltaTime;
            if (controlsTimer <= 0f) controlsFade.Hide();
        }

        // Counter "punch" animation
        if (counterPunch > 0f)
        {
            counterPunch = Mathf.MoveTowards(counterPunch, 0f, Time.unscaledDeltaTime * 3f);
            counterText.transform.localScale = Vector3.one * (1f + counterPunch * 0.3f);
        }

        UpdateCompass(gm);
    }

    private void UpdateCompass(GameManager gm)
    {
        if (gm.player == null || Camera.main == null) return;

        Transform target = null;
        string label = "";
        float best = float.MaxValue;
        for (int i = 0; i < CrystalCollectible.Active.Count; i++)
        {
            float d = (CrystalCollectible.Active[i].transform.position - gm.player.position).sqrMagnitude;
            if (d < best) { best = d; target = CrystalCollectible.Active[i].transform; }
        }
        if (target != null) label = "Crystal  " + Mathf.RoundToInt(Mathf.Sqrt(best)) + " m";
        else if (gm.portal != null) { target = gm.portal.transform; label = "Portal  " + Mathf.RoundToInt(Vector3.Distance(target.position, gm.player.position)) + " m"; }

        if (target == null) return;
        Vector3 toTarget = target.position - gm.player.position;
        toTarget.y = 0f;
        Vector3 camForward = Camera.main.transform.forward;
        camForward.y = 0f;
        float angle = Vector3.SignedAngle(camForward, toTarget, Vector3.up);
        arrowRect.localRotation = Quaternion.Euler(0f, 0f, -angle);
        compassLabel.text = label;
    }

    private static string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.CeilToInt(seconds));
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }
}

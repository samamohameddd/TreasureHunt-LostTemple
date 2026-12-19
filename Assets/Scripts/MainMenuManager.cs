using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Main menu: title, Start Game, Instructions, Exit. The UI is built in code on top of a 3D background
/// (rotating golden crystal and temple pillars built by the scene builder).
/// ATTACH TO: MenuManager object in the MainMenu scene. Optional reference: decorCrystal (gets sparkles).
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    public Transform decorCrystal;
    public string gameSceneName = "Game";

    private UIFade menuFade, instructionsFade;
    private ScreenFader fader;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        AudioManager.EnsureExists();
        if (decorCrystal != null) ParticleFX.CreateSparkles(decorCrystal, new Color(1f, 0.85f, 0.35f), 1.2f, 18f);
        Build();
    }

    private void Build()
    {
        Canvas canvas = UIBuilder.CreateCanvas("MenuCanvas", 10);
        UIBuilder.EnsureEventSystem();
        Transform c = canvas.transform;
        Vector2 zero = Vector2.zero, one = Vector2.one;

        // Dark gradient-like side panel on the left so the text is readable over the 3D scene
        UIBuilder.Panel(c, "LeftShade", new Color(0f, 0f, 0f, 0.55f), zero, new Vector2(0.55f, 1f), zero, zero);
        UIBuilder.Panel(c, "LeftShadeEdge", new Color(0f, 0f, 0f, 0.25f), new Vector2(0.55f, 0f), new Vector2(0.65f, 1f), zero, zero);

        // --- Main menu group
        RectTransform menu = UIBuilder.Panel(c, "MainMenu", Color.clear, zero, one, zero, zero);
        menuFade = menu.gameObject.AddComponent<UIFade>();
        menuFade.Init(true);

        UIBuilder.Label(menu, "3D TREASURE HUNT", 92, UIBuilder.Gold, TextAnchor.MiddleLeft,
            new Vector2(0f, 1f), new Vector2(0.6f, 1f), new Vector2(90, -330), new Vector2(0, -170));
        UIBuilder.Label(menu, "THE LOST TEMPLE", 64, UIBuilder.Turquoise, TextAnchor.MiddleLeft,
            new Vector2(0f, 1f), new Vector2(0.6f, 1f), new Vector2(95, -420), new Vector2(0, -320));

        // Buttons are centered on the left panel (parent center is screen center, so we shift left)
        UIBuilder.MakeButton(menu, "Start Game", new Vector2(-480, 20), new Vector2(460, 90), OnStart);
        UIBuilder.MakeButton(menu, "Instructions", new Vector2(-480, -90), new Vector2(460, 90), OnInstructions);
        UIBuilder.MakeButton(menu, "Exit", new Vector2(-480, -200), new Vector2(460, 90), OnExit);

        UIBuilder.Label(menu, "Sama Mohamed  |  Karim Hassan  |  Aly Deyab", 26, Color.white, TextAnchor.LowerLeft,
            new Vector2(0f, 0f), new Vector2(0.7f, 0f), new Vector2(60, 25), new Vector2(0, 70));

        // --- Instructions group
        RectTransform instr = UIBuilder.Panel(c, "Instructions", new Color(0f, 0f, 0f, 0.8f), zero, one, zero, zero);
        RectTransform card = UIBuilder.Panel(instr, "Card", new Color(0.09f, 0.1f, 0.14f, 0.97f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-480, -400), new Vector2(480, 400));
        UIBuilder.Label(card, "HOW TO PLAY", 60, UIBuilder.Gold, TextAnchor.UpperCenter, new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -110), new Vector2(-20, -20));
        UIBuilder.Label(card,
            "MISSION\nFind the 5 magical golden crystals hidden around the temple before the timer ends. " +
            "When all five are collected the temple gate opens - walk into the glowing portal to win.\n\n" +
            "CONTROLS\nW A S D - Move\nMouse - Look around\nSpace - Jump\nE - Interact / collect (walking into a crystal also collects it)\nESC - Pause\nF1 - Show graphics matrices (Model / View / Projection)",
            30, Color.white, TextAnchor.UpperLeft, zero, one, new Vector2(50, 130), new Vector2(-50, -125), false);
        UIBuilder.MakeButton(card, "Back", new Vector2(0, -330), new Vector2(360, 80), OnBack);
        instructionsFade = instr.gameObject.AddComponent<UIFade>();
        instructionsFade.Init(false);

        fader = ScreenFader.Create(canvas);
    }

    private void OnStart() { fader.FadeOutAndLoad(gameSceneName); }
    private void OnInstructions() { menuFade.Hide(); instructionsFade.Show(); }
    private void OnBack() { instructionsFade.Hide(); menuFade.Show(); }

    private void OnExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

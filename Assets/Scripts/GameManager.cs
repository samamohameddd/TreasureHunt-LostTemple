using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Intro, Playing, Paused, Won, Lost }

/// <summary>
/// Central game rules: state machine, crystal counter, countdown timer, win / lose / pause / restart.
/// ATTACH TO: GameManager object in the Game scene.
/// References: player, gate, portal.
/// Timer rule: the countdown runs while playing. When all crystals are collected the countdown stops
/// (the player has beaten the lose condition) and only the elapsed time keeps counting for the score.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Rules")]
    public int totalCrystals = 5;
    public float timeLimit = 300f;       // seconds (5 minutes)
    public float introDuration = 6f;

    [Header("Scene References")]
    public Transform player;
    public GateController gate;
    public PortalController portal;

    public GameState State { get; private set; }
    public int CrystalsCollected { get; private set; }
    public float TimeRemaining { get; private set; }
    public float ElapsedTime { get; private set; }
    public bool IsPlaying { get { return State == GameState.Playing; } }
    public bool AllCollected { get { return CrystalsCollected >= totalCrystals; } }
    public float IntroProgress { get { return Mathf.Clamp01(introTimer / introDuration); } }

    private float introTimer;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        AudioManager.EnsureExists();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        TimeRemaining = timeLimit;
        State = GameState.Intro;
        SetCursorLocked(true);
        UIManager ui = UIManager.Instance;
        if (ui != null)
        {
            ui.SetCounter(0, totalCrystals);
            ui.SetObjective("Find the " + totalCrystals + " golden crystals hidden around the temple.");
            ui.ShowIntro(true);
        }
    }

    void Update()
    {
        switch (State)
        {
            case GameState.Intro:
                introTimer += Time.deltaTime;
                if (introTimer >= introDuration) BeginPlaying();
                break;

            case GameState.Playing:
                ElapsedTime += Time.deltaTime;
                if (!AllCollected)
                {
                    TimeRemaining -= Time.deltaTime;
                    if (TimeRemaining <= 0f) { TimeRemaining = 0f; LoseGame(); }
                }
                if (Input.GetKeyDown(KeyCode.Escape)) PauseGame();
                break;

            case GameState.Paused:
                if (Input.GetKeyDown(KeyCode.Escape)) ResumeGame();
                break;
        }
    }

    private void BeginPlaying()
    {
        State = GameState.Playing;
        UIManager ui = UIManager.Instance;
        if (ui != null)
        {
            ui.ShowIntro(false);
            ui.ShowControls();
            ui.ShowMessage("Find all " + totalCrystals + " crystals before time runs out!", 4f);
        }
    }

    /// <summary>Called by a crystal. Returns false if collecting is not allowed right now.</summary>
    public bool TryCollectCrystal()
    {
        if (State != GameState.Playing) return false;
        CrystalsCollected++;
        UIManager ui = UIManager.Instance;
        if (ui != null) ui.SetCounter(CrystalsCollected, totalCrystals);
        if (gate != null) gate.SetProgress(CrystalsCollected);
        AudioManager.PlaySfx("collect");

        if (AllCollected)
        {
            if (gate != null) gate.Unlock();
            if (portal != null) portal.Activate();
            if (ui != null)
            {
                ui.ShowMessage("All crystals collected! The temple gate has been unlocked!", 5f);
                ui.SetObjective("The gate is open! Enter the glowing portal inside the temple.");
            }
        }
        else if (ui != null)
        {
            ui.ShowMessage("Crystal collected! " + (totalCrystals - CrystalsCollected) + " to go.", 2.5f);
        }
        return true;
    }

    /// <summary>Called by the portal. Only works when all crystals were collected.</summary>
    public void WinGame()
    {
        if (State != GameState.Playing || !AllCollected) return;
        State = GameState.Won;
        SetCursorLocked(false);
        AudioManager.PlaySfx("win");
        if (UIManager.Instance != null) UIManager.Instance.ShowWin(ElapsedTime, CrystalsCollected, totalCrystals);
        StartCoroutine(Fireworks());
    }

    private void LoseGame()
    {
        State = GameState.Lost;
        SetCursorLocked(false);
        AudioManager.PlaySfx("lose");
        if (UIManager.Instance != null) UIManager.Instance.ShowLose(CrystalsCollected, totalCrystals);
    }

    // Victory completion animation: colourful particle bursts around the player
    private IEnumerator Fireworks()
    {
        Color[] colors = { new Color(1f, 0.85f, 0.3f), new Color(0.3f, 1f, 1f), new Color(1f, 0.5f, 0.8f), Color.white };
        for (int i = 0; i < 14; i++)
        {
            if (player != null)
            {
                Vector3 p = player.position + new Vector3(Random.Range(-4f, 4f), Random.Range(3f, 7f), Random.Range(-4f, 4f));
                ParticleFX.CreateBurst(p, colors[i % colors.Length], 80, 7f);
            }
            yield return new WaitForSeconds(0.35f);
        }
    }

    public void PauseGame()
    {
        if (State != GameState.Playing) return;
        State = GameState.Paused;
        Time.timeScale = 0f;
        SetCursorLocked(false);
        if (UIManager.Instance != null) UIManager.Instance.ShowPause(true);
    }

    public void ResumeGame()
    {
        if (State != GameState.Paused) return;
        State = GameState.Playing;
        Time.timeScale = 1f;
        SetCursorLocked(true);
        if (UIManager.Instance != null) UIManager.Instance.ShowPause(false);
    }

    public void RestartGame() { LoadScene(SceneManager.GetActiveScene().name); }
    public void LoadMainMenu() { LoadScene("MainMenu"); }

    private void LoadScene(string sceneName)
    {
        if (UIManager.Instance != null) UIManager.Instance.FadeAndLoad(sceneName);
        else { Time.timeScale = 1f; SceneManager.LoadScene(sceneName); }
    }

    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}

using System.Collections;
using UnityEngine;

/// <summary>
/// The ancient treasure gate. Stays locked until all crystals are collected, then the door sinks into the ground.
/// ATTACH TO: GateRoot. References: door (the moving door root), socketRenderers (5 gem sockets), socketOnMaterial.
/// </summary>
public class GateController : MonoBehaviour, IInteractable
{
    public Transform door;
    public Vector3 openOffset = new Vector3(0f, -5.4f, 0f);
    public float openDuration = 3f;
    public Renderer[] socketRenderers;
    public Material socketOnMaterial;

    private bool unlocked;

    public bool CanInteract { get { return !unlocked; } }
    public string Prompt { get { return "Press E to inspect the sealed gate"; } }

    public void Interact()
    {
        if (unlocked || GameManager.Instance == null || UIManager.Instance == null) return;
        int have = GameManager.Instance.CrystalsCollected;
        int need = GameManager.Instance.totalCrystals;
        UIManager.Instance.ShowMessage("The gate is sealed. Collect all crystals (" + have + "/" + need + ").", 3f);
    }

    /// <summary>Lights up one socket per collected crystal.</summary>
    public void SetProgress(int collected)
    {
        if (socketRenderers == null || socketOnMaterial == null) return;
        for (int i = 0; i < socketRenderers.Length && i < collected; i++)
            if (socketRenderers[i] != null) socketRenderers[i].sharedMaterial = socketOnMaterial;
    }

    public void Unlock()
    {
        if (unlocked) return;
        unlocked = true;
        AudioManager.PlaySfx("gate_open");
        if (door != null) StartCoroutine(OpenRoutine());
    }

    private IEnumerator OpenRoutine()
    {
        Vector3 start = door.position;
        Vector3 end = start + openOffset;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / openDuration;
            Vector3 p = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t));
            p.x += Mathf.Sin(Time.time * 60f) * 0.02f * (1f - t);   // small rumble while opening
            door.position = p;
            yield return null;
        }
        door.position = end;
    }
}

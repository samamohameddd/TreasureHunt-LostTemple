using UnityEngine;

/// <summary>
/// The final portal. Dormant (dark) until the gate is unlocked, then glows and can be entered to win.
/// ATTACH TO: Portal root (has a trigger BoxCollider + kinematic Rigidbody).
/// References: discRenderer, activeMaterial, inactiveMaterial, portalLight, spinner (the ring).
/// </summary>
public class PortalController : MonoBehaviour
{
    public Renderer discRenderer;
    public Material activeMaterial;
    public Material inactiveMaterial;
    public Light portalLight;
    public Transform spinner;
    public float spinSpeed = 60f;

    private bool active;

    void Start()
    {
        if (discRenderer != null && inactiveMaterial != null) discRenderer.sharedMaterial = inactiveMaterial;
        if (portalLight != null) portalLight.enabled = false;
    }

    public void Activate()
    {
        if (active) return;
        active = true;
        if (discRenderer != null && activeMaterial != null) discRenderer.sharedMaterial = activeMaterial;
        if (portalLight != null) portalLight.enabled = true;
        ParticleFX.CreateSparkles(transform, new Color(0.3f, 1f, 1f), 1.8f, 30f).transform.localPosition = new Vector3(0f, 2.4f, 0f);
    }

    void Update()
    {
        if (!active) return;
        if (spinner != null) spinner.Rotate(0f, 0f, spinSpeed * Time.deltaTime, Space.Self);
        if (portalLight != null) portalLight.intensity = 3f + Mathf.Sin(Time.time * 3f) * 0.8f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!active || !other.CompareTag("Player")) return;
        if (GameManager.Instance != null) GameManager.Instance.WinGame();
    }
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A magical golden crystal. Rotates, floats, glows. Collected by walking into it OR pressing E nearby.
/// Each crystal can only be collected once. ATTACH TO: Crystal prefab root (the builder does this).
/// Reference: glowLight (child point light, optional).
/// </summary>
[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class CrystalCollectible : MonoBehaviour, IInteractable
{
    /// <summary>All crystals that have not been collected yet (used by the compass).</summary>
    public static readonly List<CrystalCollectible> Active = new List<CrystalCollectible>();

    public float rotateSpeed = 90f;        // degrees per second (rotation)
    public float floatAmplitude = 0.25f;   // metres (translation)
    public float floatSpeed = 2f;
    public float autoCollectRadius = 1.4f;
    public Light glowLight;
    public float glowPulse = 0.4f;

    private bool collected;
    private Vector3 startPosition;
    private float phase;
    private float baseIntensity;

    public bool CanInteract { get { return !collected; } }
    public string Prompt { get { return "Press E to collect the crystal"; } }

    void OnEnable() { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }

    void Awake()
    {
        SphereCollider sphere = GetComponent<SphereCollider>();
        sphere.isTrigger = true;
        sphere.radius = autoCollectRadius;

        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
    }

    void Start()
    {
        startPosition = transform.position;
        phase = Random.value * Mathf.PI * 2f;
        if (glowLight != null) baseIntensity = glowLight.intensity;
        ParticleFX.CreateSparkles(transform, new Color(1f, 0.85f, 0.35f));
    }

    void Update()
    {
        if (collected) return;
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);                  // rotation
        float offset = Mathf.Sin(Time.time * floatSpeed + phase) * floatAmplitude;
        transform.position = startPosition + Vector3.up * offset;                             // translation
        if (glowLight != null)
            glowLight.intensity = baseIntensity + Mathf.Sin(Time.time * 3f + phase) * glowPulse;
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player")) Collect();
    }

    public void Interact() { Collect(); }

    private void Collect()
    {
        if (collected) return;
        if (GameManager.Instance == null || !GameManager.Instance.TryCollectCrystal()) return;
        collected = true;
        ParticleFX.CreateBurst(transform.position, new Color(1f, 0.85f, 0.3f));
        Destroy(gameObject);
    }
}

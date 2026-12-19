using UnityEngine;

/// <summary>
/// Reusable decoration animation: rotate, bob up/down, flicker a light, pulse scale.
/// Set only the values you need. ATTACH TO: any decorative object (torch lights, floating gems, portal ring...).
/// </summary>
public class DecorAnimator : MonoBehaviour
{
    public Vector3 rotateSpeed;            // degrees per second (local space)
    public float bobAmplitude;             // metres
    public float bobSpeed = 1.5f;
    public float flickerAmount;            // light intensity variation (needs a Light on this object)
    public float flickerSpeed = 8f;
    public float pulseScale;               // 0.1 = +-10% scale
    public float pulseSpeed = 2f;

    private Vector3 startLocalPosition;
    private Vector3 startScale;
    private Light lightComponent;
    private float baseIntensity;
    private float seed;

    void Start()
    {
        startLocalPosition = transform.localPosition;
        startScale = transform.localScale;
        lightComponent = GetComponent<Light>();
        if (lightComponent != null) baseIntensity = lightComponent.intensity;
        seed = Random.value * 100f;
    }

    void Update()
    {
        if (rotateSpeed != Vector3.zero)
            transform.Rotate(rotateSpeed * Time.deltaTime, Space.Self);

        if (bobAmplitude > 0f)
            transform.localPosition = startLocalPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed + seed) * bobAmplitude);

        if (flickerAmount > 0f && lightComponent != null)
            lightComponent.intensity = baseIntensity + (Mathf.PerlinNoise(Time.time * flickerSpeed, seed) - 0.5f) * 2f * flickerAmount;

        if (pulseScale > 0f)
            transform.localScale = startScale * (1f + Mathf.Sin(Time.time * pulseSpeed + seed) * pulseScale);
    }
}

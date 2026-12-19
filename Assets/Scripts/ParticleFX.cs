using UnityEngine;

/// <summary>
/// Creates particle effects from code (no particle assets needed).
/// Uses the additive "ParticleGlow" material from Resources/Materials.
/// </summary>
public static class ParticleFX
{
    private static Material glowMaterial;

    private static Material GetGlowMaterial()
    {
        if (glowMaterial == null)
        {
            glowMaterial = Resources.Load<Material>("Materials/ParticleGlow");
            if (glowMaterial == null)
            {
                Shader s = Shader.Find("Legacy Shaders/Particles/Additive");
                if (s != null) glowMaterial = new Material(s);
            }
        }
        return glowMaterial;
    }

    private static void ApplyMaterial(GameObject go)
    {
        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        Material m = GetGlowMaterial();
        if (r != null && m != null) r.sharedMaterial = m;
    }

    /// <summary>Continuous gentle sparkles that float around an object (crystals, portal).</summary>
    public static ParticleSystem CreateSparkles(Transform parent, Color color, float radius = 0.7f, float rate = 10f)
    {
        GameObject go = new GameObject("Sparkles");
        go.transform.SetParent(parent, false);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop();

        ParticleSystem.MainModule main = ps.main;
        main.loop = true;
        main.duration = 2f;
        main.startLifetime = 1.6f;
        main.startSpeed = 0.25f;
        main.startSize = 0.14f;
        main.startColor = color;
        main.maxParticles = 80;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = -0.05f;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = rate;

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = radius;

        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        ApplyMaterial(go);
        ps.Play();
        return ps;
    }

    /// <summary>One-shot burst (crystal pickup, victory fireworks). Destroys itself.</summary>
    public static void CreateBurst(Vector3 position, Color color, int count = 60, float speed = 5f)
    {
        GameObject go = new GameObject("Burst");
        go.transform.position = position;
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop();

        ParticleSystem.MainModule main = ps.main;
        main.loop = false;
        main.duration = 1f;
        main.startLifetime = 1.2f;
        main.startSpeed = speed;
        main.startSize = 0.25f;
        main.startColor = color;
        main.gravityModifier = 0.4f;
        main.maxParticles = 200;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)count) });

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;

        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        ApplyMaterial(go);
        ps.Play();
        Object.Destroy(go, 3f);
    }
}

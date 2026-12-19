using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// EDITOR ONLY. Generates every asset the game needs from code so the project has no external dependencies:
/// procedural textures (PNG), materials, a custom crystal mesh, prefabs and audio (WAV).
/// Called by TreasureHuntBuilder.BuildAll().
/// </summary>
public static class THAssets
{
    // Textures
    public static Texture2D texStone, texTiles, texGrass, texWood, texGlow;
    // Materials
    public static Material grass, stone, tiles, wood, gold, metalGold, crystalGold, turquoise, portalOn, portalOff;
    public static Material socketOff, socketOn, trunk, leaves, rock, skin, tunic, leather, ember, particleGlow, sky, darkStone;
    // Mesh + prefabs
    public static Mesh crystalMesh;
    public static GameObject crystalPrefab, treePrefab, rockPrefab, bushPrefab, pillarPrefab;

    // ------------------------------------------------------------------ entry point
    public static void GenerateAll()
    {
        string[] folders = { "Scripts", "Scenes", "Materials", "Textures", "Models", "Prefabs", "Animations", "UI", "Shaders", "Resources" };
        foreach (string f in folders) EnsureFolder("Assets", f);
        EnsureFolder("Assets/Resources", "Audio");
        EnsureFolder("Assets/Resources", "Materials");

        GenerateTextures();
        GenerateAudio();
        CreateMaterials();
        crystalMesh = BuildCrystalMesh();
        CreatePrefabs();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    public static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }

    // ------------------------------------------------------------------ helper: create a primitive
    public static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale, Material mat, bool collider = true)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        if (parent != null) g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localScale = localScale;
        if (mat != null) g.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider)
        {
            Collider c = g.GetComponent<Collider>();
            if (c != null) UnityEngine.Object.DestroyImmediate(c);
        }
        return g;
    }

    // ------------------------------------------------------------------ textures (all tileable)
    private static float Hash(float a, float b)
    {
        return Mathf.Repeat(Mathf.Sin(a * 127.1f + b * 311.7f) * 43758.5453f, 1f);
    }

    /// <summary>Tileable Perlin noise: x,y in 0..1, s = integer number of noise cells across the texture.</summary>
    private static float TileNoise(float x, float y, float s)
    {
        float u = x * s, v = y * s;
        float a = Mathf.PerlinNoise(u, v);
        float b = Mathf.PerlinNoise(u - s, v);
        float c = Mathf.PerlinNoise(u, v - s);
        float d = Mathf.PerlinNoise(u - s, v - s);
        return (a * (s - u) * (s - v) + b * u * (s - v) + c * (s - u) * v + d * u * v) / (s * s);
    }

    private static Texture2D SaveTexture(string name, int size, Func<float, float, Color> pixel)
    {
        string path = "Assets/Textures/" + name + ".png";
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, true);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                t.SetPixel(x, y, pixel((float)x / size, (float)y / size));
        t.Apply();
        File.WriteAllBytes(path, t.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path);
        TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.wrapMode = TextureWrapMode.Repeat;
        imp.mipmapEnabled = true;
        imp.anisoLevel = 4;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void GenerateTextures()
    {
        // Stone bricks (walls, pillars, roof)
        texStone = SaveTexture("Stone", 256, (x, y) =>
        {
            float n = TileNoise(x, y, 4) * 0.6f + TileNoise(x, y, 16) * 0.4f;
            float row = Mathf.Floor(y * 4f);
            float xo = (row % 2f) * 0.125f;
            float bx = Mathf.Repeat((x + xo) * 2f, 1f);
            float by = Mathf.Repeat(y * 4f, 1f);
            float brickId = Hash(Mathf.Floor((x + xo) * 2f), row);
            float shade = 0.55f + n * 0.35f + (brickId - 0.5f) * 0.12f;
            bool mortar = bx < 0.03f || by < 0.05f;
            if (mortar) shade *= 0.55f;
            return new Color(shade * 1.02f, shade * 0.98f, shade * 0.9f, 1f);
        });

        // Floor tiles (paths, temple platform)
        texTiles = SaveTexture("StoneTiles", 256, (x, y) =>
        {
            float n = TileNoise(x, y, 8) * 0.5f + TileNoise(x, y, 32) * 0.5f;
            float tx = Mathf.Floor(x * 4f), ty = Mathf.Floor(y * 4f);
            float tileTint = (Hash(tx, ty) - 0.5f) * 0.14f;
            float fx = Mathf.Repeat(x * 4f, 1f), fy = Mathf.Repeat(y * 4f, 1f);
            bool gap = fx < 0.04f || fy < 0.04f;
            float shade = 0.62f + n * 0.25f + tileTint;
            if (gap) shade *= 0.5f;
            return new Color(shade * 1.0f, shade * 0.95f, shade * 0.82f, 1f);
        });

        // Grass
        texGrass = SaveTexture("Grass", 256, (x, y) =>
        {
            float n = TileNoise(x, y, 8) * 0.5f + TileNoise(x, y, 32) * 0.35f + Hash(Mathf.Floor(x * 256f), Mathf.Floor(y * 256f)) * 0.15f;
            Color dark = new Color(0.12f, 0.32f, 0.1f);
            Color light = new Color(0.38f, 0.62f, 0.2f);
            return Color.Lerp(dark, light, n);
        });

        // Wood planks (gate door)
        texWood = SaveTexture("Wood", 256, (x, y) =>
        {
            float plank = Mathf.Floor(x * 5f);
            float fx = Mathf.Repeat(x * 5f, 1f);
            float grain = Mathf.Sin(x * Mathf.PI * 2f * 64f + TileNoise(x, y, 4) * 12f) * 0.5f + 0.5f;
            float tint = (Hash(plank, 3f) - 0.5f) * 0.15f;
            float shade = 0.35f + grain * 0.12f + TileNoise(x, y, 8) * 0.12f + tint;
            if (fx < 0.04f || fx > 0.97f) shade *= 0.45f;
            return new Color(shade * 1.25f, shade * 0.85f, shade * 0.5f, 1f);
        });

        // Soft glow dot for particles
        texGlow = SaveTexture("GlowDot", 64, (x, y) =>
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(0.5f, 0.5f)) * 2f;
            float a = Mathf.Clamp01(1f - d);
            a = a * a;
            return new Color(1f, 1f, 1f, a);
        });
    }

    // ------------------------------------------------------------------ materials
    private static Material NewMaterial(string name, Shader shader, string folder = "Assets/Materials")
    {
        string path = folder + "/" + name + ".mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) AssetDatabase.DeleteAsset(path);
        Material m = new Material(shader);
        AssetDatabase.CreateAsset(m, path);
        return m;
    }

    private static Material Std(string name, Color color, Texture tex, float smooth, float metal)
    {
        Material m = NewMaterial(name, Shader.Find("Standard"));
        m.color = color;
        if (tex != null) m.mainTexture = tex;
        m.SetFloat("_Glossiness", smooth);
        m.SetFloat("_Metallic", metal);
        return m;
    }

    private static void Emit(Material m, Color c)
    {
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", c);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
    }

    private static Material Gold(string name, Color diffuse, Color spec, float shininess, Color glow, Color rim, float rimStrength)
    {
        Shader s = Shader.Find("TreasureHunt/BlinnPhongGold");
        if (s == null) s = Shader.Find("Standard");   // fallback if the shader failed to compile
        Material m = NewMaterial(name, s);
        m.SetColor("_Color", diffuse);
        if (m.HasProperty("_SpecColor")) m.SetColor("_SpecColor", spec);
        if (m.HasProperty("_Shininess")) m.SetFloat("_Shininess", shininess);
        if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", glow);
        if (m.HasProperty("_RimColor")) m.SetColor("_RimColor", rim);
        if (m.HasProperty("_RimStrength")) m.SetFloat("_RimStrength", rimStrength);
        return m;
    }

    private static void CreateMaterials()
    {
        grass = Std("M_Grass", Color.white, texGrass, 0.05f, 0f);
        stone = Std("M_Stone", Color.white, texStone, 0.2f, 0f);
        tiles = Std("M_StoneTiles", Color.white, texTiles, 0.35f, 0f);
        wood = Std("M_Wood", Color.white, texWood, 0.25f, 0f);
        darkStone = Std("M_DarkStone", new Color(0.25f, 0.27f, 0.3f), texStone, 0.5f, 0.1f);
        rock = Std("M_Rock", new Color(0.8f, 0.8f, 0.82f), texStone, 0.15f, 0f);
        trunk = Std("M_TreeTrunk", new Color(0.35f, 0.22f, 0.12f), null, 0.1f, 0f);
        leaves = Std("M_Leaves", new Color(0.18f, 0.5f, 0.2f), null, 0.12f, 0f);
        skin = Std("M_Skin", new Color(0.9f, 0.7f, 0.55f), null, 0.2f, 0f);
        tunic = Std("M_Tunic", new Color(0.15f, 0.45f, 0.6f), null, 0.2f, 0f);
        leather = Std("M_Leather", new Color(0.4f, 0.26f, 0.13f), null, 0.3f, 0f);

        // Custom Blinn-Phong materials (diffuse + specular + rim)
        crystalGold = Gold("M_CrystalGold", new Color(1f, 0.78f, 0.15f), new Color(1f, 0.95f, 0.7f), 0.85f, new Color(0.35f, 0.2f, 0f), new Color(1f, 0.9f, 0.5f), 0.8f);
        gold = Gold("M_Gold", new Color(0.9f, 0.7f, 0.15f), new Color(1f, 0.9f, 0.6f), 0.7f, new Color(0.08f, 0.05f, 0f), new Color(1f, 0.85f, 0.4f), 0.3f);
        metalGold = Gold("M_MetalGold", new Color(0.8f, 0.6f, 0.1f), new Color(1f, 0.92f, 0.65f), 0.95f, Color.black, new Color(1f, 0.85f, 0.4f), 0.2f);
        socketOff = Std("M_SocketOff", new Color(0.12f, 0.1f, 0.08f), null, 0.6f, 0.4f);
        socketOn = Std("M_SocketOn", new Color(0.2f, 0.9f, 0.9f), null, 0.9f, 0f);
        Emit(socketOn, new Color(0.3f, 1.6f, 1.6f));

        turquoise = Std("M_Turquoise", new Color(0.2f, 0.85f, 0.85f), null, 0.9f, 0f);
        Emit(turquoise, new Color(0.15f, 0.8f, 0.8f));
        portalOn = Std("M_PortalActive", new Color(0.25f, 0.9f, 1f), null, 0.9f, 0f);
        Emit(portalOn, new Color(0.3f, 1.4f, 1.8f));
        portalOff = Std("M_PortalInactive", new Color(0.1f, 0.12f, 0.15f), null, 0.6f, 0.3f);
        ember = Std("M_Ember", new Color(1f, 0.5f, 0.1f), null, 0.3f, 0f);
        Emit(ember, new Color(2f, 0.9f, 0.2f));

        Shader add = Shader.Find("Legacy Shaders/Particles/Additive");
        if (add == null) add = Shader.Find("Particles/Standard Unlit");
        particleGlow = NewMaterial("ParticleGlow", add, "Assets/Resources/Materials");
        if (particleGlow.HasProperty("_MainTex")) particleGlow.SetTexture("_MainTex", texGlow);
        if (particleGlow.HasProperty("_TintColor")) particleGlow.SetColor("_TintColor", new Color(1f, 1f, 1f, 0.6f));

        Shader skyShader = Shader.Find("Skybox/Procedural");
        sky = NewMaterial("M_Sky", skyShader != null ? skyShader : Shader.Find("Standard"));
        if (skyShader != null)
        {
            sky.SetFloat("_SunSize", 0.06f);
            sky.SetFloat("_AtmosphereThickness", 1.05f);
            sky.SetColor("_SkyTint", new Color(0.5f, 0.6f, 0.85f));
            sky.SetColor("_GroundColor", new Color(0.45f, 0.5f, 0.4f));
        }
    }

    // ------------------------------------------------------------------ custom crystal mesh (flat-shaded hexagonal bipyramid)
    private static Mesh BuildCrystalMesh()
    {
        const int sides = 6;
        Vector3 top = new Vector3(0f, 1.0f, 0f);
        Vector3 bottom = new Vector3(0f, -0.9f, 0f);
        Vector3[] upper = new Vector3[sides];
        Vector3[] lower = new Vector3[sides];
        for (int i = 0; i < sides; i++)
        {
            float a = i * Mathf.PI * 2f / sides;
            upper[i] = new Vector3(Mathf.Cos(a) * 0.5f, 0.35f, Mathf.Sin(a) * 0.5f);
            lower[i] = new Vector3(Mathf.Cos(a) * 0.5f, -0.3f, Mathf.Sin(a) * 0.5f);
        }

        System.Collections.Generic.List<Vector3> verts = new System.Collections.Generic.List<Vector3>();
        System.Collections.Generic.List<Vector2> uvs = new System.Collections.Generic.List<Vector2>();
        System.Collections.Generic.List<int> tris = new System.Collections.Generic.List<int>();
        Vector3 center = new Vector3(0f, 0.05f, 0f);

        Action<Vector3, Vector3, Vector3> addTri = (a, b, c) =>
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            Vector3 centroid = (a + b + c) / 3f - center;
            if (Vector3.Dot(n, centroid) < 0f) { Vector3 t = b; b = c; c = t; }   // make the face point outward
            int start = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            uvs.Add(new Vector2(0f, 0f)); uvs.Add(new Vector2(1f, 0f)); uvs.Add(new Vector2(0.5f, 1f));
            tris.Add(start); tris.Add(start + 1); tris.Add(start + 2);
        };

        for (int i = 0; i < sides; i++)
        {
            int j = (i + 1) % sides;
            addTri(top, upper[i], upper[j]);            // upper cone
            addTri(upper[i], lower[i], lower[j]);       // prism side (2 triangles)
            addTri(upper[i], lower[j], upper[j]);
            addTri(bottom, lower[j], lower[i]);         // lower cone
        }

        Mesh mesh = new Mesh();
        mesh.name = "CrystalMesh";
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();   // unique vertices per face -> flat shading, facets catch specular highlights
        mesh.RecalculateBounds();

        string path = "Assets/Models/CrystalMesh.asset";
        if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    // ------------------------------------------------------------------ prefabs
    private static GameObject SavePrefab(GameObject root, string name)
    {
        string path = "Assets/Prefabs/" + name + ".prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
        return prefab;
    }

    private static void CreatePrefabs()
    {
        // --- Crystal
        GameObject crystal = new GameObject("Crystal");
        GameObject meshGO = new GameObject("CrystalMesh");
        meshGO.transform.SetParent(crystal.transform, false);
        meshGO.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
        meshGO.AddComponent<MeshFilter>().sharedMesh = crystalMesh;
        meshGO.AddComponent<MeshRenderer>().sharedMaterial = crystalGold;
        GameObject lightGO = new GameObject("GlowLight");
        lightGO.transform.SetParent(crystal.transform, false);
        Light glow = lightGO.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.8f, 0.3f);
        glow.range = 6f;
        glow.intensity = 1.6f;
        glow.shadows = LightShadows.None;
        CrystalCollectible cc = crystal.AddComponent<CrystalCollectible>();
        cc.glowLight = glow;
        crystalPrefab = SavePrefab(crystal, "Crystal");

        // --- Tree
        GameObject tree = new GameObject("Tree");
        Prim(PrimitiveType.Cylinder, "Trunk", tree.transform, new Vector3(0, 1.5f, 0), new Vector3(0.5f, 1.5f, 0.5f), trunk);
        Prim(PrimitiveType.Sphere, "Leaves1", tree.transform, new Vector3(0, 4.2f, 0), new Vector3(3.4f, 3f, 3.4f), leaves, false);
        Prim(PrimitiveType.Sphere, "Leaves2", tree.transform, new Vector3(0.7f, 5.3f, 0.3f), new Vector3(2.4f, 2.2f, 2.4f), leaves, false);
        Prim(PrimitiveType.Sphere, "Leaves3", tree.transform, new Vector3(-0.8f, 4.7f, -0.5f), new Vector3(2.2f, 2f, 2.2f), leaves, false);
        treePrefab = SavePrefab(tree, "Tree");

        // --- Rock
        GameObject rockGO = new GameObject("Rock");
        Prim(PrimitiveType.Sphere, "RockMesh", rockGO.transform, new Vector3(0, 0.3f, 0), new Vector3(1.8f, 1.1f, 1.4f), rock);
        rockPrefab = SavePrefab(rockGO, "Rock");

        // --- Bush (no collider)
        GameObject bush = new GameObject("Bush");
        Prim(PrimitiveType.Sphere, "BushMesh", bush.transform, new Vector3(0, 0.35f, 0), new Vector3(1.3f, 0.9f, 1.3f), leaves, false);
        bushPrefab = SavePrefab(bush, "Bush");

        // --- Pillar (stone shaft, base, capital + gold rings that show specular highlights)
        GameObject pillar = new GameObject("Pillar");
        Prim(PrimitiveType.Cube, "Base", pillar.transform, new Vector3(0, 0.25f, 0), new Vector3(2f, 0.5f, 2f), stone);
        Prim(PrimitiveType.Cylinder, "Shaft", pillar.transform, new Vector3(0, 3.25f, 0), new Vector3(1.2f, 2.75f, 1.2f), stone);
        Prim(PrimitiveType.Cube, "Capital", pillar.transform, new Vector3(0, 6.25f, 0), new Vector3(1.9f, 0.5f, 1.9f), stone);
        Prim(PrimitiveType.Cylinder, "GoldRingLow", pillar.transform, new Vector3(0, 1.0f, 0), new Vector3(1.35f, 0.07f, 1.35f), metalGold, false);
        Prim(PrimitiveType.Cylinder, "GoldRingHigh", pillar.transform, new Vector3(0, 5.3f, 0), new Vector3(1.35f, 0.07f, 1.35f), metalGold, false);
        pillarPrefab = SavePrefab(pillar, "Pillar");
    }

    // ------------------------------------------------------------------ audio (synthesised WAV files)
    private const int Rate = 22050;

    private static void AddNote(float[] buf, float start, float dur, float freq, float amp, float decay)
    {
        int s0 = (int)(start * Rate);
        int n = (int)(dur * Rate);
        for (int i = 0; i < n && s0 + i < buf.Length; i++)
        {
            float t = (float)i / Rate;
            float env = Mathf.Min(1f, t * 150f) * Mathf.Exp(-t * decay);
            float w = Mathf.Sin(2f * Mathf.PI * freq * t) + 0.4f * Mathf.Sin(4f * Mathf.PI * freq * t) + 0.15f * Mathf.Sin(6f * Mathf.PI * freq * t);
            buf[s0 + i] += amp * env * w;
        }
    }

    private static void WriteWav(string name, float[] data)
    {
        string path = "Assets/Resources/Audio/" + name + ".wav";
        using (FileStream fs = new FileStream(path, FileMode.Create))
        using (BinaryWriter w = new BinaryWriter(fs))
        {
            int n = data.Length;
            w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            w.Write(36 + n * 2);
            w.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
            w.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            w.Write(16);
            w.Write((short)1);
            w.Write((short)1);
            w.Write(Rate);
            w.Write(Rate * 2);
            w.Write((short)2);
            w.Write((short)16);
            w.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            w.Write(n * 2);
            for (int i = 0; i < n; i++)
                w.Write((short)(Mathf.Clamp(data[i], -1f, 1f) * 30000f));
        }
        AssetDatabase.ImportAsset(path);
    }

    private static void GenerateAudio()
    {
        // Crystal collect: bright three-note chime
        float[] collect = new float[(int)(1.0f * Rate)];
        AddNote(collect, 0.00f, 0.8f, 880f, 0.25f, 6f);
        AddNote(collect, 0.08f, 0.8f, 1318.5f, 0.22f, 6f);
        AddNote(collect, 0.16f, 0.8f, 1760f, 0.2f, 6f);
        WriteWav("collect", collect);

        // Gate opening: low rumble
        float[] gate = new float[(int)(3.2f * Rate)];
        System.Random rng = new System.Random(5);
        float lp = 0f;
        for (int i = 0; i < gate.Length; i++)
        {
            float t = (float)i / Rate;
            float env = Mathf.Sqrt(Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 3.2f)));
            lp += ((float)rng.NextDouble() * 2f - 1f - lp) * 0.04f;
            gate[i] = (lp * 3f + Mathf.Sin(2f * Mathf.PI * 48f * t) * 0.25f + Mathf.Sin(2f * Mathf.PI * 61f * t) * 0.15f) * env * 0.6f;
        }
        WriteWav("gate_open", gate);

        // Win fanfare
        float[] win = new float[(int)(3.0f * Rate)];
        AddNote(win, 0.00f, 1.5f, 523.25f, 0.2f, 2.5f);
        AddNote(win, 0.15f, 1.5f, 659.25f, 0.2f, 2.5f);
        AddNote(win, 0.30f, 1.5f, 783.99f, 0.2f, 2.5f);
        AddNote(win, 0.45f, 2.0f, 1046.5f, 0.2f, 2f);
        AddNote(win, 0.80f, 2.0f, 523.25f, 0.12f, 1.5f);
        AddNote(win, 0.80f, 2.0f, 659.25f, 0.12f, 1.5f);
        AddNote(win, 0.80f, 2.0f, 783.99f, 0.12f, 1.5f);
        WriteWav("win", win);

        // Lose: descending notes
        float[] lose = new float[(int)(2.5f * Rate)];
        AddNote(lose, 0.0f, 1.2f, 392f, 0.25f, 3f);
        AddNote(lose, 0.3f, 1.2f, 349.2f, 0.25f, 3f);
        AddNote(lose, 0.6f, 1.2f, 311.1f, 0.25f, 3f);
        AddNote(lose, 0.9f, 1.4f, 261.6f, 0.25f, 2.5f);
        WriteWav("lose", lose);

        // Ambient music: 24 s seamless loop of slow minor pads with soft bell arpeggios
        float seconds = 24f;
        float[] music = new float[(int)(seconds * Rate)];
        float[][] chords =
        {
            new float[] { 220f, 261.6f, 329.6f },   // Am
            new float[] { 174.6f, 220f, 261.6f },   // F
            new float[] { 130.8f, 261.6f, 329.6f }, // C
            new float[] { 196f, 246.9f, 293.7f }    // G
        };
        float chordLen = seconds / 4f;
        for (int c = 0; c < 4; c++)
        {
            int s0 = (int)(c * chordLen * Rate);
            int n = (int)(chordLen * Rate);
            for (int i = 0; i < n; i++)
            {
                float t = (float)(s0 + i) / Rate;
                float u = (float)i / n;
                float env = Mathf.Pow(Mathf.Sin(Mathf.PI * u), 2f);   // zero at both ends -> loops without clicks
                float v = 0f;
                for (int k = 0; k < 3; k++)
                {
                    float f = chords[c][k];
                    v += Mathf.Sin(2f * Mathf.PI * f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * f * 1.004f * t);
                }
                v += 0.8f * Mathf.Sin(2f * Mathf.PI * chords[c][0] * 0.5f * t);
                music[s0 + i] += v * env * 0.07f;
            }
        }
        int step = 0;
        for (float start = 0f; start < 21f; start += 0.75f, step++)
        {
            float[] chord = chords[(int)(start / chordLen) % 4];
            float f = chord[(step * 2) % 3] * 2f;
            AddNote(music, start, 3f, f, 0.05f, 3f);
        }
        WriteWav("ambient_music", music);
    }
}

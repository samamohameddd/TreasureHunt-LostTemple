using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// EDITOR ONLY. One click builds the whole game:  menu  Treasure Hunt > Build Everything.
/// Creates textures, materials, audio, prefabs, then the MainMenu and Game scenes with every
/// script attached and every reference connected. Safe to run again (it regenerates everything).
/// </summary>
public static class TreasureHuntBuilder
{
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string GameScenePath = "Assets/Scenes/Game.unity";

    // Key points of the map (x, z) - used for paths and to keep trees away from important places
    private static readonly Vector3 Spawn = new Vector3(0f, 0.05f, -26f);
    private static readonly Vector3 Hub = new Vector3(0f, 0f, -6f);
    private static readonly Vector3[] CrystalPositions =
    {
        new Vector3(-18f, 1.4f, -12f),   // 1: west ruins
        new Vector3(17f, 1.4f, -16f),    // 2: east meadow
        new Vector3(-10f, 1.4f, 5f),     // 3: ruined arch
        new Vector3(21f, 2.4f, 3f),      // 4: on the raised stone platform (jump!)
        new Vector3(-24f, 1.4f, -26f)    // 5: far south-west corner
    };

    [MenuItem("Treasure Hunt/Build Everything (run this first)")]
    public static void BuildAll()
    {
        if (GraphicsSettings.currentRenderPipeline != null)
        {
            EditorUtility.DisplayDialog("Wrong render pipeline",
                "This project uses a Scriptable Render Pipeline (URP/HDRP).\n\nThe game is written for the BUILT-IN render pipeline. " +
                "Create a new project with the '3D (Built-in Render Pipeline)' template and copy the Assets folder into it.", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog("Build Treasure Hunt",
                "This (re)generates textures, materials, audio, prefabs and the MainMenu + Game scenes.\nIt takes a few seconds. Continue?", "Build", "Cancel"))
            return;

        EditorUtility.DisplayProgressBar("Treasure Hunt", "Generating assets...", 0.2f);
        THAssets.GenerateAll();

        EditorUtility.DisplayProgressBar("Treasure Hunt", "Building Game scene...", 0.6f);
        BuildGameScene();
        EditorUtility.DisplayProgressBar("Treasure Hunt", "Building MainMenu scene...", 0.9f);
        BuildMenuScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true)
        };
        EditorSceneManager.OpenScene(MenuScenePath);
        EditorUtility.ClearProgressBar();

        string inputNote = FixInputHandler();
        EditorUtility.DisplayDialog("Done!",
            "The MainMenu and Game scenes were created and added to Build Settings.\n\nPress Play in the MainMenu scene." + inputNote, "OK");
    }

    // The scripts use the classic Input Manager (Input.GetAxis). Make sure it is enabled.
    private static string FixInputHandler()
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if (assets == null || assets.Length == 0) return "";
        SerializedObject so = new SerializedObject(assets[0]);
        SerializedProperty p = so.FindProperty("activeInputHandler");
        if (p == null || p.intValue != 1) return "";
        p.intValue = 2;   // 2 = Both
        so.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
        return "\n\nActive Input Handling was switched to 'Both'. If Unity asks to restart the editor, click Yes.";
    }

    // ================================================================== shared helpers
    private static void SetupLighting(float sunIntensity)
    {
        GameObject sun = new GameObject("Sun (Directional Light)");
        Light l = sun.AddComponent<Light>();
        l.type = LightType.Directional;
        l.color = new Color(1f, 0.94f, 0.8f);          // warm sunlight
        l.intensity = sunIntensity;
        l.shadows = LightShadows.Soft;                 // shadows from the sun
        l.shadowStrength = 0.85f;
        sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        RenderSettings.sun = l;

        RenderSettings.skybox = THAssets.sky;
        RenderSettings.ambientMode = AmbientMode.Trilight;   // ambient/environment lighting
        RenderSettings.ambientSkyColor = new Color(0.5f, 0.62f, 0.8f);
        RenderSettings.ambientEquatorColor = new Color(0.5f, 0.5f, 0.46f);
        RenderSettings.ambientGroundColor = new Color(0.27f, 0.24f, 0.19f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.72f, 0.82f, 0.9f);
        RenderSettings.fogStartDistance = 45f;
        RenderSettings.fogEndDistance = 140f;
        QualitySettings.shadowDistance = 60f;
    }

    private static GameObject Env(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale,
        Material mat, float tilesPerUnit = 0f, bool collider = true)
    {
        GameObject g = THAssets.Prim(type, name, parent, pos, scale, mat, collider);
        if (tilesPerUnit > 0f && mat != null)
        {
            Material inst = new Material(mat);
            inst.name = mat.name + " (tiled)";
            float tx = Mathf.Max(scale.x, scale.z) * tilesPerUnit;
            float ty = Mathf.Max(scale.y, Mathf.Min(scale.x, scale.z)) * tilesPerUnit;
            inst.mainTextureScale = new Vector2(tx, ty);
            g.GetComponent<Renderer>().sharedMaterial = inst;
        }
        GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.BatchingStatic);
        return g;
    }

    private static GameObject Spawn_Prefab(GameObject prefab, Transform parent, Vector3 pos, float yaw = 0f, float scale = 1f)
    {
        GameObject g = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        g.transform.SetParent(parent, false);
        g.transform.position = pos;
        g.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        g.transform.localScale = Vector3.one * scale;
        return g;
    }

    private static void SetLayerRecursively(GameObject g, int layer)
    {
        g.layer = layer;
        foreach (Transform t in g.transform) SetLayerRecursively(t.gameObject, layer);
    }

    private static float DistToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
        return Vector2.Distance(p, a + ab * t);
    }

    // ================================================================== GAME SCENE
    private static void BuildGameScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupLighting(1.25f);

        Transform env = new GameObject("Environment").transform;
        Transform pathsRoot = new GameObject("Paths").transform; pathsRoot.SetParent(env);
        Transform natureRoot = new GameObject("Nature").transform; natureRoot.SetParent(env);
        Transform templeRoot = new GameObject("Temple").transform; templeRoot.SetParent(env);
        Transform ruinsRoot = new GameObject("Ruins").transform; ruinsRoot.SetParent(env);
        Transform decorRoot = new GameObject("Decorations").transform; decorRoot.SetParent(env);

        // ---------- ground and boundary walls
        Env(PrimitiveType.Cube, "Ground", env, new Vector3(0, -0.5f, 0), new Vector3(64, 1, 64), THAssets.grass, 0.5f);
        Env(PrimitiveType.Cube, "Wall North", env, new Vector3(0, 3, 31), new Vector3(64, 6, 2), THAssets.stone, 0.5f);
        Env(PrimitiveType.Cube, "Wall South", env, new Vector3(0, 3, -31), new Vector3(64, 6, 2), THAssets.stone, 0.5f);
        Env(PrimitiveType.Cube, "Wall East", env, new Vector3(31, 3, 0), new Vector3(2, 6, 64), THAssets.stone, 0.5f);
        Env(PrimitiveType.Cube, "Wall West", env, new Vector3(-31, 3, 0), new Vector3(2, 6, 64), THAssets.stone, 0.5f);

        // ---------- temple wall with the treasure gate (z = 12)
        Env(PrimitiveType.Cube, "Temple Wall Left", templeRoot, new Vector3(-16.5f, 3, 12), new Vector3(27, 6, 1.5f), THAssets.stone, 0.5f);
        Env(PrimitiveType.Cube, "Temple Wall Right", templeRoot, new Vector3(16.5f, 3, 12), new Vector3(27, 6, 1.5f), THAssets.stone, 0.5f);
        Spawn_Prefab(THAssets.pillarPrefab, templeRoot, new Vector3(-3.8f, 0, 12));
        Spawn_Prefab(THAssets.pillarPrefab, templeRoot, new Vector3(3.8f, 0, 12));
        Env(PrimitiveType.Cube, "Gate Lintel", templeRoot, new Vector3(0, 5.6f, 12), new Vector3(10.6f, 1.2f, 1.8f), THAssets.stone, 0.5f);
        Env(PrimitiveType.Cube, "Gate Lintel Gold Trim", templeRoot, new Vector3(0, 6.28f, 12), new Vector3(10.8f, 0.12f, 1.95f), THAssets.metalGold, 0f, false);

        GameObject gateRoot = new GameObject("GateRoot");
        gateRoot.transform.SetParent(templeRoot);
        gateRoot.transform.position = new Vector3(0, 0, 12);
        GameObject doorRoot = new GameObject("DoorRoot");
        doorRoot.transform.SetParent(gateRoot.transform, false);
        doorRoot.transform.localPosition = new Vector3(0, 2.5f, 0);
        Env(PrimitiveType.Cube, "Door Panel (wood texture)", doorRoot.transform, Vector3.zero, new Vector3(5.6f, 5f, 0.8f), THAssets.wood, 0.4f);
        float[] bandY = { -1.7f, 0f, 1.7f };
        foreach (float y in bandY)
            Env(PrimitiveType.Cube, "Gold Band", doorRoot.transform, new Vector3(0, y, -0.43f), new Vector3(5.7f, 0.16f, 0.1f), THAssets.metalGold, 0f, false);
        Env(PrimitiveType.Cube, "Gold Strip", doorRoot.transform, new Vector3(0, 0, -0.44f), new Vector3(0.2f, 5f, 0.1f), THAssets.metalGold, 0f, false);
        GameObject emblem = new GameObject("Door Emblem");
        emblem.transform.SetParent(doorRoot.transform, false);
        emblem.transform.localPosition = new Vector3(0, -0.8f, -0.7f);
        emblem.transform.localScale = Vector3.one * 0.6f;
        emblem.AddComponent<MeshFilter>().sharedMesh = THAssets.crystalMesh;
        emblem.AddComponent<MeshRenderer>().sharedMaterial = THAssets.crystalGold;

        Renderer[] sockets = new Renderer[5];
        for (int i = 0; i < 5; i++)
        {
            GameObject s = Env(PrimitiveType.Sphere, "Gem Socket " + (i + 1), doorRoot.transform,
                new Vector3(-1.6f + i * 0.8f, 1.95f, -0.5f), Vector3.one * 0.38f, THAssets.socketOff, 0f, false);
            sockets[i] = s.GetComponent<Renderer>();
        }
        GateController gate = gateRoot.AddComponent<GateController>();
        gate.door = doorRoot.transform;
        gate.socketRenderers = sockets;
        gate.socketOnMaterial = THAssets.socketOn;

        // ---------- temple interior: platform, steps, pillars, roof, back wall
        Env(PrimitiveType.Cube, "Temple Platform", templeRoot, new Vector3(0, 0.25f, 22), new Vector3(18, 0.5f, 14), THAssets.tiles, 0.5f);
        Env(PrimitiveType.Cube, "Temple Step", templeRoot, new Vector3(0, 0.125f, 14.05f), new Vector3(8, 0.25f, 1.9f), THAssets.tiles, 0.5f);
        foreach (float x in new float[] { -7.5f, 7.5f })
            foreach (float z in new float[] { 17f, 26f })
                Spawn_Prefab(THAssets.pillarPrefab, templeRoot, new Vector3(x, 0.5f, z));
        Env(PrimitiveType.Cube, "Temple Roof", templeRoot, new Vector3(0, 7.4f, 22), new Vector3(19, 0.8f, 13.5f), THAssets.stone, 0.5f);
        Env(PrimitiveType.Cube, "Temple Roof Gold Trim", templeRoot, new Vector3(0, 7.85f, 22), new Vector3(19.4f, 0.1f, 14f), THAssets.metalGold, 0f, false);
        Env(PrimitiveType.Cube, "Temple Back Wall", templeRoot, new Vector3(0, 4f, 28.7f), new Vector3(18, 7, 0.8f), THAssets.stone, 0.5f);

        // ---------- portal
        GameObject portalRoot = new GameObject("Portal");
        portalRoot.transform.SetParent(templeRoot);
        portalRoot.transform.position = new Vector3(0, 0.5f, 26.8f);
        BoxCollider portalTrigger = portalRoot.AddComponent<BoxCollider>();
        portalTrigger.isTrigger = true;
        portalTrigger.center = new Vector3(0, 2.4f, 0);
        portalTrigger.size = new Vector3(3.4f, 4.2f, 1.4f);
        Rigidbody portalBody = portalRoot.AddComponent<Rigidbody>();
        portalBody.isKinematic = true;
        portalBody.useGravity = false;
        Env(PrimitiveType.Cube, "Portal Base", portalRoot.transform, new Vector3(0, 0.15f, 0), new Vector3(3.4f, 0.3f, 1.4f), THAssets.metalGold, 0f, false);
        GameObject disc = Env(PrimitiveType.Cylinder, "Portal Disc", portalRoot.transform, new Vector3(0, 2.4f, 0), new Vector3(3.6f, 0.05f, 3.6f), THAssets.portalOff, 0f, false);
        disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        DecorAnimator discPulse = disc.AddComponent<DecorAnimator>();
        discPulse.pulseScale = 0.03f;
        discPulse.pulseSpeed = 3f;
        GameObject ring = new GameObject("Portal Ring");
        ring.transform.SetParent(portalRoot.transform, false);
        ring.transform.localPosition = new Vector3(0, 2.4f, 0);
        for (int i = 0; i < 18; i++)
        {
            float a = i * 360f / 18f;
            Vector3 p = new Vector3(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad), 0f) * 2.0f;
            GameObject seg = Env(PrimitiveType.Cube, "Ring Segment", ring.transform, p, new Vector3(0.62f, 0.2f, 0.25f), THAssets.metalGold, 0f, false);
            seg.transform.localRotation = Quaternion.Euler(0, 0, a + 90f);
        }
        GameObject portalLightGO = new GameObject("Portal Light");
        portalLightGO.transform.SetParent(portalRoot.transform, false);
        portalLightGO.transform.localPosition = new Vector3(0, 2.4f, -1.2f);
        Light portalLight = portalLightGO.AddComponent<Light>();
        portalLight.type = LightType.Point;
        portalLight.color = new Color(0.3f, 0.95f, 1f);
        portalLight.range = 14f;
        portalLight.intensity = 3f;
        portalLight.shadows = LightShadows.None;
        PortalController portal = portalRoot.AddComponent<PortalController>();
        portal.discRenderer = disc.GetComponent<Renderer>();
        portal.activeMaterial = THAssets.portalOn;
        portal.inactiveMaterial = THAssets.portalOff;
        portal.portalLight = portalLight;
        portal.spinner = ring.transform;

        // ---------- ruins (decorative)
        Spawn_Prefab(THAssets.pillarPrefab, ruinsRoot, new Vector3(-15.5f, 0, -13.5f), 20f, 1f).transform.localScale = new Vector3(1f, 0.5f, 1f);
        Spawn_Prefab(THAssets.pillarPrefab, ruinsRoot, new Vector3(-21f, 0, -9f), 0f, 1f).transform.localScale = new Vector3(1f, 0.7f, 1f);
        GameObject fallen = Env(PrimitiveType.Cylinder, "Fallen Column", ruinsRoot, new Vector3(-20f, 0.6f, -14.5f), new Vector3(1.2f, 2.5f, 1.2f), THAssets.stone, 0.5f);
        fallen.transform.rotation = Quaternion.Euler(0, 25f, 90f);
        Spawn_Prefab(THAssets.pillarPrefab, ruinsRoot, new Vector3(-13.2f, 0, 3f)).transform.localScale = new Vector3(1f, 0.7f, 1f);
        Spawn_Prefab(THAssets.pillarPrefab, ruinsRoot, new Vector3(-6.8f, 0, 3f)).transform.localScale = new Vector3(1f, 0.7f, 1f);
        Env(PrimitiveType.Cube, "Ruined Arch Beam", ruinsRoot, new Vector3(-10f, 4.85f, 3f), new Vector3(7.8f, 0.8f, 1.7f), THAssets.stone, 0.5f);
        Spawn_Prefab(THAssets.pillarPrefab, ruinsRoot, new Vector3(14f, 0, -19f), 0f, 1f).transform.localScale = new Vector3(0.9f, 0.6f, 0.9f);

        // raised stone platform + steps for crystal 4
        Env(PrimitiveType.Cube, "Raised Platform", ruinsRoot, new Vector3(21f, 0.5f, 3f), new Vector3(4f, 1f, 4f), THAssets.tiles, 0.5f);
        Env(PrimitiveType.Cube, "Platform Step", ruinsRoot, new Vector3(18.3f, 0.25f, 3f), new Vector3(2f, 0.5f, 3f), THAssets.tiles, 0.5f);

        // ---------- braziers with flickering fire (point lights)
        Vector3[] braziers = { new Vector3(-5.5f, 0, 10.2f), new Vector3(5.5f, 0, 10.2f), new Vector3(-4.5f, 0.5f, 16.5f), new Vector3(4.5f, 0.5f, 16.5f) };
        foreach (Vector3 bp in braziers)
        {
            GameObject b = new GameObject("Brazier");
            b.transform.SetParent(decorRoot);
            b.transform.position = bp;
            THAssets.Prim(PrimitiveType.Cylinder, "Pole", b.transform, new Vector3(0, 0.6f, 0), new Vector3(0.15f, 0.6f, 0.15f), THAssets.darkStone);
            THAssets.Prim(PrimitiveType.Cylinder, "Bowl", b.transform, new Vector3(0, 1.25f, 0), new Vector3(0.6f, 0.15f, 0.6f), THAssets.metalGold, false);
            THAssets.Prim(PrimitiveType.Sphere, "Fire", b.transform, new Vector3(0, 1.55f, 0), new Vector3(0.4f, 0.5f, 0.4f), THAssets.ember, false);
            GameObject fl = new GameObject("FireLight");
            fl.transform.SetParent(b.transform, false);
            fl.transform.localPosition = new Vector3(0, 1.7f, 0);
            Light fire = fl.AddComponent<Light>();
            fire.type = LightType.Point;
            fire.color = new Color(1f, 0.6f, 0.2f);
            fire.range = 9f;
            fire.intensity = 1.6f;
            fire.shadows = LightShadows.None;
            DecorAnimator flick = fl.AddComponent<DecorAnimator>();
            flick.flickerAmount = 0.5f;
            flick.flickerSpeed = 9f;
        }

        // ---------- floating turquoise gems (moving decorative objects)
        Vector3[] floaters = { new Vector3(-8.5f, 4.2f, 14f), new Vector3(8.5f, 4.2f, 14f), new Vector3(-8.5f, 4.2f, 20f), new Vector3(8.5f, 4.2f, 20f) };
        foreach (Vector3 fp in floaters)
        {
            GameObject f = new GameObject("Floating Gem");
            f.transform.SetParent(decorRoot);
            f.transform.position = fp;
            f.transform.localScale = Vector3.one * 0.55f;
            f.AddComponent<MeshFilter>().sharedMesh = THAssets.crystalMesh;
            f.AddComponent<MeshRenderer>().sharedMaterial = THAssets.turquoise;
            DecorAnimator da = f.AddComponent<DecorAnimator>();
            da.rotateSpeed = new Vector3(0, 70f, 0);
            da.bobAmplitude = 0.35f;
        }

        // ---------- stone paths guiding the player
        Vector3[][] segments =
        {
            new[] { Spawn, Hub },
            new[] { Hub, new Vector3(0, 0, 10f) },
            new[] { Hub, new Vector3(-10f, 0, 3f) },
            new[] { Hub, new Vector3(16.5f, 0, 3f) },
            new[] { Hub, new Vector3(17f, 0, -15f) },
            new[] { Hub, new Vector3(-17f, 0, -12f) },
            new[] { Spawn, new Vector3(-23f, 0, -26f) }
        };
        List<Vector4> segList = new List<Vector4>();
        foreach (Vector3[] seg in segments)
        {
            AddPathSlabs(pathsRoot, seg[0], seg[1]);
            segList.Add(new Vector4(seg[0].x, seg[0].z, seg[1].x, seg[1].z));
        }

        // ---------- trees, rocks, bushes (deterministic random so everyone gets the same map)
        System.Random rng = new System.Random(7);
        List<Vector2> placed = new List<Vector2>();
        int treesPlaced = 0;
        for (int attempt = 0; attempt < 800 && treesPlaced < 38; attempt++)
        {
            Vector2 p = new Vector2((float)(rng.NextDouble() * 54 - 27), (float)(rng.NextDouble() * 38 - 28));
            if (!IsFreeSpot(p, segList, placed, 3f, 5.5f, 4f)) continue;
            Spawn_Prefab(THAssets.treePrefab, natureRoot, new Vector3(p.x, 0, p.y), (float)rng.NextDouble() * 360f, 0.8f + (float)rng.NextDouble() * 0.6f);
            placed.Add(p);
            treesPlaced++;
        }
        Vector2[] northTrees = { new Vector2(-15, 18), new Vector2(-21, 25), new Vector2(16, 20), new Vector2(22, 26), new Vector2(-25, 17), new Vector2(25, 18) };
        foreach (Vector2 p in northTrees)
        {
            Spawn_Prefab(THAssets.treePrefab, natureRoot, new Vector3(p.x, 0, p.y), (float)rng.NextDouble() * 360f, 1f);
            placed.Add(p);
        }
        int rocksPlaced = 0;
        for (int attempt = 0; attempt < 600 && rocksPlaced < 26; attempt++)
        {
            Vector2 p = new Vector2((float)(rng.NextDouble() * 56 - 28), (float)(rng.NextDouble() * 56 - 28));
            if (p.y > 10f && p.y < 14f) continue;
            if (p.y > 14f && Mathf.Abs(p.x) < 11f) continue;
            if (!IsFreeSpot(p, segList, placed, 2.5f, 4f, 2.5f)) continue;
            Spawn_Prefab(THAssets.rockPrefab, natureRoot, new Vector3(p.x, 0, p.y), (float)rng.NextDouble() * 360f, 0.6f + (float)rng.NextDouble() * 0.9f);
            placed.Add(p);
            rocksPlaced++;
        }
        int bushesPlaced = 0;
        for (int attempt = 0; attempt < 600 && bushesPlaced < 45; attempt++)
        {
            Vector2 p = new Vector2((float)(rng.NextDouble() * 56 - 28), (float)(rng.NextDouble() * 56 - 28));
            if (p.y > 10f && p.y < 14f) continue;
            if (p.y > 14f && Mathf.Abs(p.x) < 11f) continue;
            if (!IsFreeSpot(p, segList, placed, 1.6f, 3f, 1.5f)) continue;
            Spawn_Prefab(THAssets.bushPrefab, natureRoot, new Vector3(p.x, 0, p.y), (float)rng.NextDouble() * 360f, 0.7f + (float)rng.NextDouble() * 0.8f);
            placed.Add(p);
            bushesPlaced++;
        }

        // ---------- crystals
        Transform crystalRoot = new GameObject("Crystals").transform;
        for (int i = 0; i < CrystalPositions.Length; i++)
        {
            GameObject c = Spawn_Prefab(THAssets.crystalPrefab, crystalRoot, CrystalPositions[i]);
            c.name = "Crystal " + (i + 1);
        }

        // ---------- graphics demo cube (translate + rotate + scale, F1 overlay with matrices)
        GameObject demo = THAssets.Prim(PrimitiveType.Cube, "Graphics Demo Cube", decorRoot, new Vector3(3.5f, 1.8f, -22f), Vector3.one * 0.8f, THAssets.turquoise, false);
        GraphicsTechniqueDemo demoScript = demo.AddComponent<GraphicsTechniqueDemo>();
        demoScript.centerPosition = demo.transform.position;

        // ---------- player
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = Spawn;
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.4f;
        cc.center = new Vector3(0, 0.9f, 0);
        cc.stepOffset = 0.5f;
        cc.slopeLimit = 50f;

        GameObject explorer = new GameObject("Explorer");
        explorer.transform.SetParent(player.transform, false);
        GameObject body = new GameObject("Body");
        body.transform.SetParent(explorer.transform, false);
        THAssets.Prim(PrimitiveType.Cube, "Torso", body.transform, new Vector3(0, 1.1f, 0), new Vector3(0.55f, 0.6f, 0.3f), THAssets.tunic, false);
        THAssets.Prim(PrimitiveType.Sphere, "Head", body.transform, new Vector3(0, 1.58f, 0), new Vector3(0.38f, 0.38f, 0.38f), THAssets.skin, false);
        THAssets.Prim(PrimitiveType.Cylinder, "Hat Brim", body.transform, new Vector3(0, 1.74f, 0), new Vector3(0.58f, 0.015f, 0.58f), THAssets.leather, false);
        THAssets.Prim(PrimitiveType.Cylinder, "Hat Crown", body.transform, new Vector3(0, 1.8f, 0), new Vector3(0.3f, 0.07f, 0.3f), THAssets.leather, false);
        THAssets.Prim(PrimitiveType.Cube, "Backpack", body.transform, new Vector3(0, 1.1f, -0.24f), new Vector3(0.4f, 0.5f, 0.2f), THAssets.leather, false);
        THAssets.Prim(PrimitiveType.Sphere, "Eye L", body.transform, new Vector3(-0.07f, 1.6f, 0.17f), Vector3.one * 0.06f, THAssets.darkStone, false);
        THAssets.Prim(PrimitiveType.Sphere, "Eye R", body.transform, new Vector3(0.07f, 1.6f, 0.17f), Vector3.one * 0.06f, THAssets.darkStone, false);
        Transform legL = MakeLimb(explorer.transform, "Leg L", new Vector3(-0.15f, 0.8f, 0), new Vector3(0.22f, 0.8f, 0.25f), 0.4f, THAssets.leather);
        Transform legR = MakeLimb(explorer.transform, "Leg R", new Vector3(0.15f, 0.8f, 0), new Vector3(0.22f, 0.8f, 0.25f), 0.4f, THAssets.leather);
        Transform armL = MakeLimb(explorer.transform, "Arm L", new Vector3(-0.38f, 1.38f, 0), new Vector3(0.17f, 0.6f, 0.17f), 0.3f, THAssets.skin);
        Transform armR = MakeLimb(explorer.transform, "Arm R", new Vector3(0.38f, 1.38f, 0), new Vector3(0.17f, 0.6f, 0.17f), 0.3f, THAssets.skin);

        // ---------- camera
        GameObject camGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camGO.tag = "MainCamera";
        Camera cam = camGO.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 60f;
        camGO.transform.position = Spawn + new Vector3(0, 3, -6);
        ThirdPersonCamera tpc = camGO.AddComponent<ThirdPersonCamera>();
        tpc.target = player.transform;

        PlayerMovement pm = player.AddComponent<PlayerMovement>();
        pm.cameraTransform = camGO.transform;
        player.AddComponent<PlayerInteractor>();
        ExplorerAnimator anim = player.AddComponent<ExplorerAnimator>();
        anim.movement = pm;
        anim.legLeft = legL; anim.legRight = legR; anim.armLeft = armL; anim.armRight = armR; anim.body = body.transform;
        SetLayerRecursively(player, 2);   // "Ignore Raycast" so the camera's wall-check ray never hits the player

        // ---------- managers
        GameObject gmGO = new GameObject("GameManager");
        GameManager gm = gmGO.AddComponent<GameManager>();
        gm.player = player.transform;
        gm.gate = gate;
        gm.portal = portal;
        new GameObject("UIManager").AddComponent<UIManager>();

        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), GameScenePath);
    }

    private static Transform MakeLimb(Transform parent, string name, Vector3 pivotPos, Vector3 size, float halfLength, Material mat)
    {
        GameObject pivot = new GameObject(name + " Pivot");
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = pivotPos;
        THAssets.Prim(PrimitiveType.Cube, name, pivot.transform, new Vector3(0, -halfLength, 0), size, mat, false);
        return pivot.transform;
    }

    private static bool IsFreeSpot(Vector2 p, List<Vector4> segments, List<Vector2> placed, float pathClearance, float crystalClearance, float spacing)
    {
        if (Vector2.Distance(p, new Vector2(Spawn.x, Spawn.z)) < 6f) return false;
        if (p.y > 9f && p.y < 14f) return false;   // keep the gate approach clear
        foreach (Vector3 c in CrystalPositions)
            if (Vector2.Distance(p, new Vector2(c.x, c.z)) < crystalClearance) return false;
        foreach (Vector4 s in segments)
            if (DistToSegment(p, new Vector2(s.x, s.y), new Vector2(s.z, s.w)) < pathClearance) return false;
        if (p.x > 17f && p.x < 25f && p.y > -1f && p.y < 7f) return false;   // raised platform area
        foreach (Vector2 o in placed)
            if (Vector2.Distance(p, o) < spacing) return false;
        return true;
    }

    private static void AddPathSlabs(Transform parent, Vector3 a, Vector3 b)
    {
        Vector3 dir = b - a;
        float len = dir.magnitude;
        int count = Mathf.CeilToInt(len / 1.7f);
        float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        for (int i = 0; i <= count; i++)
        {
            Vector3 p = a + dir * (i / (float)count);
            GameObject slab = Env(PrimitiveType.Cube, "Path Slab", parent, new Vector3(p.x, 0.03f, p.z), new Vector3(1.5f, 0.06f, 1.5f), THAssets.tiles, 0f, false);
            slab.transform.rotation = Quaternion.Euler(0, yaw + ((i % 3) - 1) * 4f, 0);
        }
    }

    // ================================================================== MAIN MENU SCENE
    private static void BuildMenuScene()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetupLighting(1.0f);

        Transform root = new GameObject("MenuBackground").transform;
        Env(PrimitiveType.Cylinder, "Temple Floor", root, new Vector3(0, -0.1f, 0), new Vector3(30, 0.2f, 30), THAssets.tiles, 0.15f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI * 2f / 8f;
            Spawn_Prefab(THAssets.pillarPrefab, root, new Vector3(Mathf.Cos(a) * 9f, 0, Mathf.Sin(a) * 9f), -i * 45f);
        }
        GameObject pedestal = Env(PrimitiveType.Cylinder, "Pedestal", root, new Vector3(0, 0.4f, 0), new Vector3(2.2f, 0.4f, 2.2f), THAssets.stone, 0.5f);

        GameObject bigCrystal = new GameObject("Big Crystal");
        bigCrystal.transform.SetParent(root);
        bigCrystal.transform.position = new Vector3(0, 2.6f, 0);
        bigCrystal.transform.localScale = Vector3.one * 1.8f;
        bigCrystal.AddComponent<MeshFilter>().sharedMesh = THAssets.crystalMesh;
        bigCrystal.AddComponent<MeshRenderer>().sharedMaterial = THAssets.crystalGold;
        DecorAnimator spin = bigCrystal.AddComponent<DecorAnimator>();
        spin.rotateSpeed = new Vector3(0, 40f, 0);
        spin.bobAmplitude = 0.2f;

        GameObject glowGO = new GameObject("Crystal Glow");
        glowGO.transform.SetParent(root);
        glowGO.transform.position = new Vector3(0, 3f, -1.5f);
        Light glow = glowGO.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.8f, 0.35f);
        glow.range = 14f;
        glow.intensity = 2.2f;
        glow.shadows = LightShadows.None;

        GameObject pivot = new GameObject("Camera Pivot");
        pivot.transform.position = new Vector3(0, 0, 0);
        DecorAnimator orbit = pivot.AddComponent<DecorAnimator>();
        orbit.rotateSpeed = new Vector3(0, 5f, 0);
        GameObject camGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camGO.tag = "MainCamera";
        camGO.transform.SetParent(pivot.transform, false);
        camGO.transform.localPosition = new Vector3(-3.5f, 2.6f, -11f);
        camGO.transform.localRotation = Quaternion.Euler(6f, 0f, 0f);
        Camera cam = camGO.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.fieldOfView = 55f;

        GameObject mm = new GameObject("MenuManager");
        MainMenuManager manager = mm.AddComponent<MainMenuManager>();
        manager.decorCrystal = bigCrystal.transform;

        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), MenuScenePath);
    }
}

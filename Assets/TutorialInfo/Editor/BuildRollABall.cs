using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.AI.Navigation;

public static class BuildRollABall
{
    private const string ScenePath = "Assets/Scenes/RollABall.unity";

    public static string All()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");
        AssetDatabase.Refresh();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.30f, 0.36f, 0.48f);
        RenderSettings.ambientIntensity = 0.75f;
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.025f, 0.055f, 0.10f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.008f;

        Material floorMat = MakeMaterial("Arena", new Color(0.045f, 0.085f, 0.13f), 0.32f, 0.48f);
        Material wallMat = MakeMaterial("Barrier", new Color(0.055f, 0.16f, 0.23f), 0.42f, 0.55f);
        Material trimMat = MakeMaterial("NeonTrim", new Color(0.025f, 0.3f, 0.38f), 0.35f, 0.55f, new Color(0.02f, 0.55f, 0.72f));
        Material gridMat = MakeMaterial("Grid", new Color(0.035f, 0.11f, 0.16f), 0.18f, 0.3f);
        Material ballMat = MakeMaterial("Player", new Color(0.025f, 0.68f, 0.92f), 0.68f, 0.62f);
        Material orbMat = MakeMaterial("EnergyOrb", new Color(1f, 0.52f, 0.08f), 0.55f, 0.5f, new Color(0.95f, 0.27f, 0.025f));
        Material orbCoreMat = MakeMaterial("OrbCore", new Color(1f, 0.8f, 0.3f), 0.08f, 0.25f, new Color(1f, 0.62f, 0.12f));
        Material enemyMat = MakeMaterial("Chaser", new Color(0.72f, 0.045f, 0.12f), 0.32f, 0.52f, new Color(0.55f, 0.015f, 0.045f));
        Material baseMat = MakeMaterial("ArenaBase", new Color(0.018f, 0.03f, 0.055f), 0.5f, 0.5f);
        Material obstacleMat = MakeMaterial("Obstacle", new Color(0.045f, 0.085f, 0.13f), 0.58f, 0.68f);
        Material obstacleGlowMat = MakeMaterial("ObstacleSignal", new Color(1f, 0.29f, 0.045f), 0.25f, 0.45f, new Color(1f, 0.18f, 0.025f));

        Cube("Arena Foundation", new Vector3(0f, -1.08f, 0f), new Vector3(22f, 0.18f, 22f), baseMat);
        GameObject floor = Cube("Arena Floor", Vector3.zero, new Vector3(20f, 1f, 20f), floorMat);
        floor.transform.position = new Vector3(0f, -0.5f, 0f);
        Cube("North Barrier", new Vector3(0f, 0.5f, 9.5f), new Vector3(20f, 1f, 1f), wallMat);
        Cube("South Barrier", new Vector3(0f, 0.5f, -9.5f), new Vector3(20f, 1f, 1f), wallMat);
        Cube("East Barrier", new Vector3(9.5f, 0.5f, 0f), new Vector3(1f, 1f, 20f), wallMat);
        Cube("West Barrier", new Vector3(-9.5f, 0.5f, 0f), new Vector3(1f, 1f, 20f), wallMat);
        AddArenaTrim(trimMat, gridMat);
        AddObstacles(obstacleMat, obstacleGlowMat, orbCoreMat);

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(-7.5f, 0.55f, -7.5f);
        player.GetComponent<Renderer>().sharedMaterial = ballMat;
        player.AddComponent<PlayerController>();
        Rigidbody body = player.GetComponent<Rigidbody>();
        body.mass = 1f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        body.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationY;

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 58f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.backgroundColor = new Color(0.07f, 0.12f, 0.19f);
        cameraObject.AddComponent<AudioListener>();
        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        follow.SetTarget(player.transform);
        follow.SetOffset(new Vector3(0f, 16f, -9.5f));
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 11f, -8f);
        cameraObject.transform.LookAt(player.transform.position);

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        light.color = new Color(0.78f, 0.88f, 1f);
        light.shadows = LightShadows.Soft;
        lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        AddPointLight("North Cyan Glow", new Vector3(0f, 2.6f, 8.7f), new Color(0.08f, 0.62f, 1f), 3.2f, 10f);
        AddPointLight("South Cyan Glow", new Vector3(0f, 2.6f, -8.7f), new Color(0.08f, 0.62f, 1f), 3.2f, 10f);

        NavMeshSurface surface = floor.AddComponent<NavMeshSurface>();
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.collectObjects = CollectObjects.All;
        surface.BuildNavMesh();

        Vector3[] orbPositions = {
            new Vector3(-5f, 0.45f, -3f), new Vector3(-2f, 0.45f, -6f),
            new Vector3(1f, 0.45f, -3f), new Vector3(5f, 0.45f, -5f),
            new Vector3(6f, 0.45f, -1f), new Vector3(3f, 0.45f, 2f),
            new Vector3(-1f, 0.45f, 3f), new Vector3(-5f, 0.45f, 4f),
            new Vector3(-2f, 0.45f, 7f), new Vector3(5f, 0.45f, 6f)
        };
        foreach (Vector3 position in orbPositions)
        {
            GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            orb.name = "Energy Orb";
            orb.transform.position = position;
            orb.transform.localScale = new Vector3(0.54f, 0.11f, 0.54f);
            orb.GetComponent<Renderer>().sharedMaterial = orbMat;
            orb.GetComponent<Collider>().isTrigger = true;
            GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            core.name = "Glowing Core";
            core.transform.SetParent(orb.transform, false);
            core.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            core.transform.localScale = Vector3.one * 0.62f;
            core.GetComponent<Renderer>().sharedMaterial = orbCoreMat;
            Object.DestroyImmediate(core.GetComponent<Collider>());
            orb.AddComponent<Collectible>();
        }

        GameObject chaser = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        chaser.name = "NavMesh Chaser";
        chaser.transform.position = new Vector3(6.5f, 0f, 6.5f);
        chaser.GetComponent<Renderer>().sharedMaterial = enemyMat;
        NavMeshAgent agent = chaser.AddComponent<NavMeshAgent>();
        agent.speed = 3.1f;
        agent.acceleration = 8f;
        agent.angularSpeed = 240f;
        agent.stoppingDistance = 0.9f;
        ChaserAI ai = chaser.AddComponent<ChaserAI>();
        ai.SetTarget(player.transform);

        GameObject canvasObject = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);

        MakePanel(canvasObject.transform, "HUD Glass Panel", new Vector2(30f, -22f), new Vector2(450f, 205f));
        Text scoreText = MakeText(canvasObject.transform, "Score", "ENERGY   0 / 10", 36, TextAnchor.UpperLeft);
        RectTransform scoreRect = scoreText.rectTransform;
        scoreRect.anchorMin = new Vector2(0f, 1f);
        scoreRect.anchorMax = new Vector2(0f, 1f);
        scoreRect.pivot = new Vector2(0f, 1f);
        scoreRect.anchoredPosition = new Vector2(50f, -39f);
        scoreRect.sizeDelta = new Vector2(320f, 50f);

        Text timerText = MakeText(canvasObject.transform, "Timer", "TIME  01:30", 30, TextAnchor.UpperLeft);
        RectTransform timerRect = timerText.rectTransform;
        timerRect.anchorMin = new Vector2(0f, 1f);
        timerRect.anchorMax = new Vector2(0f, 1f);
        timerRect.pivot = new Vector2(0f, 1f);
        timerRect.anchoredPosition = new Vector2(50f, -85f);
        timerRect.sizeDelta = new Vector2(300f, 38f);

        Text hintText = MakeText(canvasObject.transform, "Instructions", "MOVE: WASD / ARROWS", 16, TextAnchor.UpperLeft);
        RectTransform hintRect = hintText.rectTransform;
        hintRect.anchorMin = new Vector2(0f, 1f);
        hintRect.anchorMax = new Vector2(0f, 1f);
        hintRect.pivot = new Vector2(0f, 1f);
        hintRect.anchoredPosition = new Vector2(50f, -132f);
        hintRect.sizeDelta = new Vector2(400f, 22f);
        hintText.fontSize = 17;

        Text dashHintText = MakeText(canvasObject.transform, "Dash Instructions", "SPRINT: SHIFT  |  DASH: SPACE  |  RESTART: R", 14, TextAnchor.UpperLeft);
        RectTransform dashHintRect = dashHintText.rectTransform;
        dashHintRect.anchorMin = new Vector2(0f, 1f);
        dashHintRect.anchorMax = new Vector2(0f, 1f);
        dashHintRect.pivot = new Vector2(0f, 1f);
        dashHintRect.anchoredPosition = new Vector2(50f, -163f);
        dashHintRect.sizeDelta = new Vector2(400f, 22f);
        dashHintText.fontSize = 15;

        MakeStatusPanel(canvasObject.transform);
        Text messageText = MakeText(canvasObject.transform, "Status", "COLLECT EVERY ORB BEFORE TIME RUNS OUT", 22, TextAnchor.LowerCenter);
        RectTransform messageRect = messageText.rectTransform;
        messageRect.anchorMin = new Vector2(0.5f, 0f);
        messageRect.anchorMax = new Vector2(0.5f, 0f);
        messageRect.pivot = new Vector2(0.5f, 0f);
        messageRect.anchoredPosition = new Vector2(0f, 25f);
        messageRect.sizeDelta = new Vector2(900f, 45f);

        GameObject managerObject = new GameObject("Game Manager");
        GameManager manager = managerObject.AddComponent<GameManager>();
        manager.Configure(scoreText, messageText, timerText, orbPositions.Length, 90f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return "Built a 90-second Roll-a-Ball Time Attack with 10 collectibles, NavMesh chaser, Shift sprint, and Space dash in " + ScenePath;
    }

    private static GameObject Cube(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
        item.name = name;
        item.transform.position = position;
        item.transform.localScale = scale;
        item.GetComponent<Renderer>().sharedMaterial = material;
        return item;
    }

    private static void AddArenaTrim(Material trimMat, Material gridMat)
    {
        for (int i = -8; i <= 8; i += 2)
        {
            GameObject lineX = Cube("Arena Grid", new Vector3(i, 0.006f, 0f), new Vector3(0.018f, 0.012f, 18f), gridMat);
            GameObject lineZ = Cube("Arena Grid", new Vector3(0f, 0.006f, i), new Vector3(18f, 0.012f, 0.018f), gridMat);
            Object.DestroyImmediate(lineX.GetComponent<Collider>());
            Object.DestroyImmediate(lineZ.GetComponent<Collider>());
        }
        VisualStrip("North Edge Light", new Vector3(0f, 0.012f, 8.95f), new Vector3(18f, 0.025f, 0.055f), trimMat);
        VisualStrip("South Edge Light", new Vector3(0f, 0.012f, -8.95f), new Vector3(18f, 0.025f, 0.055f), trimMat);
        VisualStrip("East Edge Light", new Vector3(8.95f, 0.012f, 0f), new Vector3(0.055f, 0.025f, 18f), trimMat);
        VisualStrip("West Edge Light", new Vector3(-8.95f, 0.012f, 0f), new Vector3(0.055f, 0.025f, 18f), trimMat);
        foreach (Vector3 p in new[] { new Vector3(-9f, 0f, -9f), new Vector3(9f, 0f, -9f), new Vector3(-9f, 0f, 9f), new Vector3(9f, 0f, 9f) })
        {
            GameObject beacon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            beacon.name = "Corner Beacon";
            beacon.transform.position = p + Vector3.up * 0.62f;
            beacon.transform.localScale = new Vector3(0.22f, 0.62f, 0.22f);
            beacon.GetComponent<Renderer>().sharedMaterial = trimMat;
            Object.DestroyImmediate(beacon.GetComponent<Collider>());
        }
    }

    private static void VisualStrip(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject strip = Cube(name, position, scale, material);
        Object.DestroyImmediate(strip.GetComponent<Collider>());
    }

    private static void AddObstacles(Material shellMat, Material signalMat, Material coreMat)
    {
        AddObstacleBlock("North Cover", new Vector3(0f, 0.45f, 4.8f), new Vector3(3.2f, 0.9f, 0.7f), -7f, shellMat, signalMat);
        AddObstacleBlock("South Cover", new Vector3(0f, 0.45f, -4.8f), new Vector3(3.2f, 0.9f, 0.7f), 7f, shellMat, signalMat);
        AddObstacleBlock("West Cover", new Vector3(-4.8f, 0.45f, 0f), new Vector3(0.7f, 0.9f, 3.2f), -7f, shellMat, signalMat);
        AddObstacleBlock("East Cover", new Vector3(4.8f, 0.45f, 0f), new Vector3(0.7f, 0.9f, 3.2f), 7f, shellMat, signalMat);

        GameObject reactor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        reactor.name = "Central Reactor Obstacle";
        reactor.transform.position = new Vector3(0f, 0.62f, 0f);
        reactor.transform.localScale = new Vector3(1.65f, 0.62f, 1.65f);
        reactor.GetComponent<Renderer>().sharedMaterial = shellMat;

        GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cap.name = "Reactor Signal Ring";
        cap.transform.position = new Vector3(0f, 1.28f, 0f);
        cap.transform.localScale = new Vector3(1.3f, 0.07f, 1.3f);
        cap.GetComponent<Renderer>().sharedMaterial = signalMat;
        Object.DestroyImmediate(cap.GetComponent<Collider>());

        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.name = "Reactor Core";
        core.transform.position = new Vector3(0f, 1.56f, 0f);
        core.transform.localScale = Vector3.one * 0.42f;
        core.GetComponent<Renderer>().sharedMaterial = coreMat;
        Object.DestroyImmediate(core.GetComponent<Collider>());
    }

    private static void AddObstacleBlock(string name, Vector3 position, Vector3 size, float angle, Material shellMat, Material signalMat)
    {
        GameObject block = Cube(name, position, size, shellMat);
        block.transform.rotation = Quaternion.Euler(0f, angle, 0f);

        GameObject signal = GameObject.CreatePrimitive(PrimitiveType.Cube);
        signal.name = name + " Signal Strip";
        signal.transform.SetParent(block.transform, false);
        signal.transform.localPosition = new Vector3(0f, size.y * 0.5f + 0.01f, 0f);
        signal.transform.localScale = size.x >= size.z
            ? new Vector3(size.x * 0.72f, 0.045f, 0.075f)
            : new Vector3(0.075f, 0.045f, size.z * 0.72f);
        signal.GetComponent<Renderer>().sharedMaterial = signalMat;
        Object.DestroyImmediate(signal.GetComponent<Collider>());
    }

    private static GameObject MakePanel(Transform parent, string name, Vector2 position, Vector2 size)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        panel.GetComponent<Image>().color = new Color(0.015f, 0.045f, 0.08f, 0.82f);
        return panel;
    }

    private static GameObject MakeStatusPanel(Transform parent)
    {
        GameObject panel = new GameObject("Status Glass Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = new Vector2(0f, 18f);
        rect.sizeDelta = new Vector2(660f, 50f);
        panel.GetComponent<Image>().color = new Color(0.015f, 0.045f, 0.08f, 0.76f);
        return panel;
    }

    private static void AddPointLight(string name, Vector3 position, Color color, float intensity, float range)
    {
        GameObject item = new GameObject(name);
        item.transform.position = position;
        Light glow = item.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = color;
        glow.intensity = intensity;
        glow.range = range;
        glow.shadows = LightShadows.None;
    }

    private static Text MakeText(Transform parent, string objectName, string content, int size, TextAnchor alignment)
    {
        GameObject item = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        item.transform.SetParent(parent, false);
        Text text = item.GetComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static Material MakeMaterial(string name, Color color, float metallic, float smoothness)
    {
        return MakeMaterial(name, color, metallic, smoothness, Color.black);
    }

    private static Material MakeMaterial(string name, Color color, float metallic, float smoothness, Color emission)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (emission.maxColorComponent > 0.001f)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
        EditorUtility.SetDirty(material);
        return material;
    }
}



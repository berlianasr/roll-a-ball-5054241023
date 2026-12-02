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
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.07f, 0.12f, 0.19f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.008f;

        Material floorMat = MakeMaterial("Arena", new Color(0.09f, 0.19f, 0.25f), 0.25f, 0.2f);
        Material wallMat = MakeMaterial("Barrier", new Color(0.12f, 0.33f, 0.40f), 0.35f, 0.35f);
        Material ballMat = MakeMaterial("Player", new Color(0.04f, 0.82f, 0.95f), 0.65f, 0.35f);
        Material orbMat = MakeMaterial("EnergyOrb", new Color(1f, 0.66f, 0.12f), 0.75f, 0.42f);
        Material enemyMat = MakeMaterial("Chaser", new Color(0.92f, 0.18f, 0.31f), 0.25f, 0.3f);

        GameObject floor = Cube("Arena Floor", Vector3.zero, new Vector3(20f, 1f, 20f), floorMat);
        floor.transform.position = new Vector3(0f, -0.5f, 0f);
        Cube("North Barrier", new Vector3(0f, 0.5f, 9.5f), new Vector3(20f, 1f, 1f), wallMat);
        Cube("South Barrier", new Vector3(0f, 0.5f, -9.5f), new Vector3(20f, 1f, 1f), wallMat);
        Cube("East Barrier", new Vector3(9.5f, 0.5f, 0f), new Vector3(1f, 1f, 20f), wallMat);
        Cube("West Barrier", new Vector3(-9.5f, 0.5f, 0f), new Vector3(1f, 1f, 20f), wallMat);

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
        camera.fieldOfView = 55f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.backgroundColor = new Color(0.07f, 0.12f, 0.19f);
        cameraObject.AddComponent<AudioListener>();
        CameraFollow follow = cameraObject.AddComponent<CameraFollow>();
        follow.SetTarget(player.transform);
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 11f, -8f);
        cameraObject.transform.LookAt(player.transform.position);

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        light.color = new Color(0.78f, 0.88f, 1f);
        light.shadows = LightShadows.Soft;
        lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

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
            orb.transform.localScale = new Vector3(0.48f, 0.12f, 0.48f);
            orb.GetComponent<Renderer>().sharedMaterial = orbMat;
            orb.GetComponent<Collider>().isTrigger = true;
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

        Text scoreText = MakeText(canvasObject.transform, "Score", "ENERGY  0 / 10", 30, TextAnchor.UpperLeft);
        RectTransform scoreRect = scoreText.rectTransform;
        scoreRect.anchorMin = new Vector2(0f, 1f);
        scoreRect.anchorMax = new Vector2(0f, 1f);
        scoreRect.pivot = new Vector2(0f, 1f);
        scoreRect.anchoredPosition = new Vector2(34f, -28f);
        scoreRect.sizeDelta = new Vector2(430f, 55f);

        Text timerText = MakeText(canvasObject.transform, "Timer", "TIME  01:30", 24, TextAnchor.UpperLeft);
        RectTransform timerRect = timerText.rectTransform;
        timerRect.anchorMin = new Vector2(0f, 1f);
        timerRect.anchorMax = new Vector2(0f, 1f);
        timerRect.pivot = new Vector2(0f, 1f);
        timerRect.anchoredPosition = new Vector2(34f, -150f);
        timerRect.sizeDelta = new Vector2(300f, 55f);

        Text hintText = MakeText(canvasObject.transform, "Instructions", "WASD / ARROWS: MOVE    |    SHIFT: SPRINT", 16, TextAnchor.UpperLeft);
        RectTransform hintRect = hintText.rectTransform;
        hintRect.anchorMin = new Vector2(0f, 1f);
        hintRect.anchorMax = new Vector2(0f, 1f);
        hintRect.pivot = new Vector2(0f, 1f);
        hintRect.anchoredPosition = new Vector2(34f, -82f);
        hintRect.sizeDelta = new Vector2(760f, 45f);

        Text dashHintText = MakeText(canvasObject.transform, "Dash Instructions", "SPACE: DASH (3s COOLDOWN)    |    R: RESTART", 14, TextAnchor.UpperLeft);
        RectTransform dashHintRect = dashHintText.rectTransform;
        dashHintRect.anchorMin = new Vector2(0f, 1f);
        dashHintRect.anchorMax = new Vector2(0f, 1f);
        dashHintRect.pivot = new Vector2(0f, 1f);
        dashHintRect.anchoredPosition = new Vector2(34f, -108f);
        dashHintRect.sizeDelta = new Vector2(760f, 38f);

        Text messageText = MakeText(canvasObject.transform, "Status", "Collect every orb before time runs out!", 24, TextAnchor.LowerCenter);
        RectTransform messageRect = messageText.rectTransform;
        messageRect.anchorMin = new Vector2(0.5f, 0f);
        messageRect.anchorMax = new Vector2(0.5f, 0f);
        messageRect.pivot = new Vector2(0.5f, 0f);
        messageRect.anchoredPosition = new Vector2(0f, 28f);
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
        EditorUtility.SetDirty(material);
        return material;
    }
}

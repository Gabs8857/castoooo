using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public static class TopDownBootstrap
{
    private const string PlayerName = "Player";
    private const string GroundName = "Ground";
    private const string CameraName = "Main Camera";
    private const string HudCanvasName = "HUD Canvas";
    private const string HungerFrameName = "Hunger Frame";

    private static readonly Color PlayerBrown = new Color(0.45f, 0.25f, 0.1f, 1f);
    private static readonly Color GroundColor = new Color(0.13f, 0.17f, 0.2f, 1f);
    private static readonly Color BgColor = new Color(0.08f, 0.09f, 0.11f, 1f);
    private static readonly Color LightColor = new Color(1f, 0.86f, 0.58f, 1f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        GameObject player = SetupPlayer();
        SetupGround();
        SetupCamera(player);
        SetupHud(player);
    }

    private static GameObject SetupPlayer()
    {
        GameObject player = GameObject.Find(PlayerName) ?? new GameObject(PlayerName);
        player.transform.position = Vector3.zero;
        player.transform.localScale = new Vector3(0.5f, 0.75f, 1f);

        if (!player.GetComponent<CircleCollider2D>())
        {
            CircleCollider2D collider = player.AddComponent<CircleCollider2D>();
            collider.radius = 0.35f;
        }

        if (!player.GetComponent<TopDownPlayerController>())
            player.AddComponent<TopDownPlayerController>();

        SpriteRenderer renderer = player.GetComponent<SpriteRenderer>() ?? player.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateWhiteSprite();
        renderer.color = PlayerBrown;
        renderer.sortingOrder = 10;

        TopDownHunger hunger = player.GetComponent<TopDownHunger>() ?? player.AddComponent<TopDownHunger>();

        SetupPlayerLight(player);
        SetupGlobalLight();

        return player;
    }

    private static void SetupPlayerLight(GameObject player)
    {
        GameObject lightObj = GameObject.Find("Player Point Light") ?? new GameObject("Player Point Light");
        lightObj.transform.SetParent(player.transform, false);
        lightObj.transform.localPosition = new Vector3(0f, 0.5f, 0f);

        Light2D light = lightObj.GetComponent<Light2D>() ?? lightObj.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.pointLightInnerRadius = 3.5f;
        light.pointLightOuterRadius = 10f;
        light.falloffIntensity = 0.82f;
        light.intensity = 1.35f;
        light.color = LightColor;
        light.lightOrder = 0;
        light.blendStyleIndex = 0;
    }

    private static void SetupGlobalLight()
    {
        GameObject globalObj = GameObject.Find("Global Light 2D");
        if (globalObj != null)
        {
            Light2D light = globalObj.GetComponent<Light2D>();
            if (light != null)
                light.enabled = false;
        }
    }

    private static void SetupGround()
    {
        GameObject ground = GameObject.Find(GroundName);
        if (ground != null)
            return;

        ground = new GameObject(GroundName);
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(60f, 34f, 1f);

        SpriteRenderer renderer = ground.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateWhiteSprite();
        renderer.color = GroundColor;
        renderer.sortingOrder = 0;
    }

    private static void SetupCamera(GameObject player)
    {
        Camera camera = Camera.main;
        GameObject cameraObj = camera != null ? camera.gameObject : new GameObject(CameraName);

        if (camera == null)
            camera = cameraObj.AddComponent<Camera>();

        cameraObj.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = BgColor;

        cameraObj.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, -10f);
        cameraObj.transform.rotation = Quaternion.identity;

        TopDownCameraFollow follow = cameraObj.GetComponent<TopDownCameraFollow>() ?? cameraObj.AddComponent<TopDownCameraFollow>();
        follow.Target = player.transform;
        follow.Offset = new Vector3(0f, 0f, -10f);
        follow.SmoothTime = 0.12f;
    }

    private static void SetupHud(GameObject player)
    {
        GameObject canvas = GameObject.Find(HudCanvasName);
        if (canvas == null)
        {
            canvas = new GameObject(HudCanvasName);
            Canvas c = canvas.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 100;

            CanvasScaler scaler = canvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvas.AddComponent<GraphicRaycaster>();
        }

        SetupHungerBar(canvas, player);
    }

    private static void SetupHungerBar(GameObject canvas, GameObject player)
    {
        TopDownHunger hunger = player.GetComponent<TopDownHunger>();
        GameObject frame = GameObject.Find(HungerFrameName);

        if (frame == null)
        {
            frame = new GameObject(HungerFrameName);
            frame.transform.SetParent(canvas.transform, false);

            RectTransform frameRect = frame.AddComponent<RectTransform>();
            frameRect.anchorMin = Vector2.zero;
            frameRect.anchorMax = Vector2.zero;
            frameRect.pivot = Vector2.zero;
            frameRect.anchoredPosition = new Vector2(24f, 24f);
            frameRect.sizeDelta = new Vector2(240f, 20f);

            Image bg = frame.AddComponent<Image>();
            bg.sprite = CreateWhiteSprite();
            bg.color = new Color(0f, 0f, 0f, 0.55f);

            GameObject fill = new GameObject("Hunger Fill");
            fill.transform.SetParent(frame.transform, false);

            RectTransform fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(3f, 3f);
            fillRect.offsetMax = new Vector2(-3f, -3f);

            Image fillImg = fill.AddComponent<Image>();
            fillImg.sprite = CreateWhiteSprite();
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = (int)Image.OriginHorizontal.Left;

            TopDownHungerBarUI ui = frame.AddComponent<TopDownHungerBarUI>();
            ui.Hunger = hunger;
            ui.FillImage = fillImg;
        }
    }

    private static Sprite CreateWhiteSprite()
    {
        return Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }
}

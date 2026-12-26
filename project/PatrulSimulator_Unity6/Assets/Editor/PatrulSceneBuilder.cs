#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class PatrulSceneBuilder
{
    [MenuItem("Patrul Simulator/Создать прототип сцены")]
    public static void Build()
    {
        GameObject cityPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/satpaev_city.glb");
        GameObject carPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/police_cobalt.glb");
        if (cityPrefab == null || carPrefab == null)
        {
            EditorUtility.DisplayDialog("Patrul Simulator", "Модели ещё не импортированы. Дождись завершения импорта GLB и повтори команду.", "ОК");
            return;
        }

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var city = (GameObject)PrefabUtility.InstantiatePrefab(cityPrefab);
        city.name = "Satpaev_City";
        city.transform.position = Vector3.zero;

        var carRoot = new GameObject("Police_Cobalt_Player");
        carRoot.transform.position = new Vector3(0f, 1.2f, 0f);
        carRoot.AddComponent<Rigidbody>();
        carRoot.AddComponent<BoxCollider>().size = new Vector3(1.9f, 1.5f, 4.4f);
        var carVisual = (GameObject)PrefabUtility.InstantiatePrefab(carPrefab);
        carVisual.name = "Car_Visual";
        carVisual.transform.SetParent(carRoot.transform, false);
        carVisual.transform.localPosition = Vector3.zero;
        carVisual.transform.localRotation = Quaternion.identity;
        carRoot.AddComponent<PatrolVehicleController>();

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 1500f;
        cameraObject.AddComponent<AudioListener>();
        var follow = cameraObject.AddComponent<PatrolCameraFollow>();
        follow.SetTarget(carRoot.transform);
        cameraObject.transform.position = carRoot.transform.position + new Vector3(0f, 5.2f, -9.5f);
        cameraObject.transform.LookAt(carRoot.transform.position + Vector3.up);

        var sun = new GameObject("Sun Light");
        var light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        RenderSettings.sun = light;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;

        BuildControls(carRoot.GetComponent<PatrolVehicleController>());
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Patrul_Prototype.unity");
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Patrul Simulator", "Прототип сцены создан. Проверь положение автомобиля относительно дороги и при необходимости скорректируем точку старта.", "Отлично");
    }

    private static void BuildControls(PatrolVehicleController vehicle)
    {
        var canvasObject = new GameObject("Mobile HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;
        if (Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        CreateControl(canvasObject.transform, "ВПЕРЁД", PatrolTouchButton.Control.Forward, vehicle, new Vector2(0.86f, 0.23f), new Vector2(150, 150));
        CreateControl(canvasObject.transform, "НАЗАД", PatrolTouchButton.Control.Reverse, vehicle, new Vector2(0.86f, 0.09f), new Vector2(150, 115));
        CreateControl(canvasObject.transform, "◀", PatrolTouchButton.Control.Left, vehicle, new Vector2(0.13f, 0.13f), new Vector2(150, 150));
        CreateControl(canvasObject.transform, "▶", PatrolTouchButton.Control.Right, vehicle, new Vector2(0.29f, 0.13f), new Vector2(150, 150));
        CreateControl(canvasObject.transform, "ТОРМОЗ", PatrolTouchButton.Control.Brake, vehicle, new Vector2(0.68f, 0.09f), new Vector2(160, 110));

        var speed = new GameObject("Speed", typeof(RectTransform), typeof(Text));
        speed.transform.SetParent(canvasObject.transform, false);
        var rect = speed.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.93f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(300, 80);
        var text = speed.GetComponent<Text>();
        text.text = "0 км/ч";
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 42;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontStyle = FontStyle.Bold;
        speed.AddComponent<PatrolSpeedDisplay>().Bind(vehicle, text);
    }

    private static void CreateControl(Transform parent, string caption, PatrolTouchButton.Control control, PatrolVehicleController vehicle, Vector2 anchor, Vector2 size)
    {
        var go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(PatrolTouchButton));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
        var image = go.GetComponent<Image>();
        image.color = new Color(0.06f, 0.09f, 0.12f, 0.72f);
        var touch = go.GetComponent<PatrolTouchButton>();
        touch.Configure(control, vehicle);
        var label = new GameObject("Label", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(go.transform, false);
        var labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
        var text = label.GetComponent<Text>();
        text.text = caption;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 24;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.fontStyle = FontStyle.Bold;
        text.raycastTarget = false;
    }
}
#endif

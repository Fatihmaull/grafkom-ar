using System.IO;
using EcoWaste.AR;
using EcoWaste.Core;
using EcoWaste.Data;
using EcoWaste.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EcoWaste.Editor
{
  public static class BuildMainARScene
  {
    const string ScenePath = "Assets/Scenes/MainAR.unity";

    [MenuItem("EcoWaste/Build MainAR Scene")]
    public static void BuildScene()
    {
      Directory.CreateDirectory("Assets/Scenes");
      CreateDefaultDataAssets.GenerateAll();

      var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

      var managers = new GameObject("[Managers]");
      managers.AddComponent<ARSessionManager>();
      managers.AddComponent<MobilePerformanceSettings>();
      managers.AddComponent<MultiTargetPriorityController>();
      managers.AddComponent<AudioManager>();
      managers.AddComponent<ARSceneInitializer>();

      var arCamera = Camera.main;
      if (arCamera != null)
      {
        arCamera.gameObject.name = "ARCamera";
        arCamera.clearFlags = CameraClearFlags.SolidColor;
        arCamera.backgroundColor = Color.black;
        arCamera.nearClipPlane = 0.05f;
        arCamera.farClipPlane = 100f;
        arCamera.fieldOfView = 60f;
      }

      var lightGo = new GameObject("Directional Light");
      var light = lightGo.AddComponent<Light>();
      light.type = LightType.Directional;
      light.intensity = 0.9f;

      CreateImageTargetStub("ImageTarget_Organik", WasteCategory.Organik, new Vector3(-0.15f, 0f, 0.5f));
      CreateImageTargetStub("ImageTarget_Anorganik", WasteCategory.Anorganik, new Vector3(0f, 0f, 0.5f));
      CreateImageTargetStub("ImageTarget_B3", WasteCategory.B3, new Vector3(0.15f, 0f, 0.5f));

      CreateScreenOverlay();

      var eventSystem = new GameObject("EventSystem");
      eventSystem.AddComponent<EventSystem>();
      eventSystem.AddComponent<StandaloneInputModule>();

      EditorSceneManager.SaveScene(scene, ScenePath);
      AddSceneToBuildSettings(ScenePath);
      Debug.Log($"[EcoWaste] MainAR scene saved to {ScenePath}. Attach Vuforia ARCamera + ImageTargets after importing database.");
    }

    static void CreateImageTargetStub(string name, WasteCategory category, Vector3 localPos)
    {
      var target = new GameObject(name);
      target.transform.localPosition = localPos;

      var bundle = CreateBundleForCategory(category, out _);
      bundle.transform.SetParent(target.transform, false);

      var handler = target.AddComponent<CustomTrackableEventHandler>();
      var data = LoadCategoryData(category);
      var so = new SerializedObject(handler);
      so.FindProperty("categoryData").objectReferenceValue = data;
      so.FindProperty("contentRoot").objectReferenceValue = bundle;
      so.ApplyModifiedPropertiesWithoutUndo();

      target.AddComponent<SimulatedTrackableDriver>();
    }

    static GameObject CreateBundleForCategory(WasteCategory category, out CategoryUIRefs uiRefs)
    {
      var bundleGo = new GameObject($"ARTargetBundle_{category}");
      bundleGo.AddComponent<ARTargetBundle>();

      var modelRoot = new GameObject("ModelRoot");
      modelRoot.transform.SetParent(bundleGo.transform, false);

      WorldSpaceUIBuilder.BuildTabbedCanvas(bundleGo.transform, out uiRefs);

      var particlesGo = new GameObject("SuccessParticles");
      particlesGo.transform.SetParent(bundleGo.transform, false);
      var ps = particlesGo.AddComponent<ParticleSystem>();
      var main = ps.main;
      main.maxParticles = 20;
      main.startLifetime = 0.6f;
      main.startSpeed = 0.2f;
      main.startSize = 0.01f;
      particlesGo.AddComponent<ParticleEffectController>();

      var content = bundleGo.AddComponent<CategoryContentController>();
      var so = new SerializedObject(content);
      so.FindProperty("bundle").objectReferenceValue = bundleGo.GetComponent<ARTargetBundle>();
      so.FindProperty("modelRoot").objectReferenceValue = modelRoot.transform;
      so.FindProperty("tabController").objectReferenceValue = uiRefs.TabController;
      so.FindProperty("infoPanel").objectReferenceValue = uiRefs.InfoPanel;
      so.FindProperty("recyclingPanel").objectReferenceValue = uiRefs.RecyclingPanel;
      so.FindProperty("quizPanel").objectReferenceValue = uiRefs.QuizPanel;
      so.FindProperty("billboard").objectReferenceValue = uiRefs.CanvasRoot.GetComponent<BillboardController>();
      so.FindProperty("successParticles").objectReferenceValue = particlesGo.GetComponent<ParticleEffectController>();
      so.ApplyModifiedPropertiesWithoutUndo();

      bundleGo.SetActive(false);
      return bundleGo;
    }

    static WasteCategoryData LoadCategoryData(WasteCategory category)
    {
      var path = category switch
      {
        WasteCategory.Organik => "Assets/Data/WasteCategory_Organik.asset",
        WasteCategory.Anorganik => "Assets/Data/WasteCategory_Anorganik.asset",
        _ => "Assets/Data/WasteCategory_B3.asset"
      };
      return AssetDatabase.LoadAssetAtPath<WasteCategoryData>(path);
    }

    static void CreateScreenOverlay()
    {
      var canvasGo = new GameObject("ScreenSpace_Overlay");
      var canvas = canvasGo.AddComponent<Canvas>();
      canvas.renderMode = RenderMode.ScreenSpaceOverlay;
      canvasGo.AddComponent<CanvasScaler>();
      canvasGo.AddComponent<GraphicRaycaster>();
      canvasGo.AddComponent<ScanOverlayController>();

      var hint = CreateUiText(canvasGo.transform, "ScanningHint", "Arahkan kamera ke kartu sampah");
      var indicator = CreateUiText(canvasGo.transform, "TrackingIndicator", "Kartu terdeteksi");
      var lost = CreateUiText(canvasGo.transform, "LostHint", "Kartu hilang — arahkan kembali ke marker");

      var overlay = canvasGo.GetComponent<ScanOverlayController>();
      var so = new SerializedObject(overlay);
      so.FindProperty("scanningHint").objectReferenceValue = hint;
      so.FindProperty("trackingIndicator").objectReferenceValue = indicator;
      so.FindProperty("lostHint").objectReferenceValue = lost;
      so.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject CreateUiText(Transform parent, string name, string text)
    {
      var go = new GameObject(name);
      go.transform.SetParent(parent, false);
      var rect = go.AddComponent<RectTransform>();
      rect.anchorMin = new Vector2(0.5f, 0f);
      rect.anchorMax = new Vector2(0.5f, 0f);
      rect.pivot = new Vector2(0.5f, 0f);
      rect.anchoredPosition = new Vector2(0f, 40f);
      rect.sizeDelta = new Vector2(600f, 80f);

      var tmp = go.AddComponent<TMPro.TextMeshProUGUI>();
      tmp.text = text;
      tmp.fontSize = 28;
      tmp.alignment = TMPro.TextAlignmentOptions.Center;
      return go;
    }

    static void AddSceneToBuildSettings(string scenePath)
    {
      var scenes = EditorBuildSettings.scenes;
      foreach (var scene in scenes)
      {
        if (scene.path == scenePath)
          return;
      }

      var list = new EditorBuildSettingsScene[scenes.Length + 1];
      scenes.CopyTo(list, 0);
      list[^1] = new EditorBuildSettingsScene(scenePath, true);
      EditorBuildSettings.scenes = list;
    }
  }
}

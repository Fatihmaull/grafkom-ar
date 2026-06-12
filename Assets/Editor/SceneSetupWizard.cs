using EcoWaste.AR;
using EcoWaste.Core;
using EcoWaste.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EcoWaste.Editor
{
  public static class SceneSetupWizard
  {
    [MenuItem("EcoWaste/Create AR Target Bundle Template")]
    public static void CreateARTargetBundleTemplate()
    {
      var root = new GameObject("ARTargetBundle_Template");
      root.AddComponent<ARTargetBundle>();
      root.AddComponent<CategoryContentController>();

      var modelRoot = new GameObject("ModelRoot");
      modelRoot.transform.SetParent(root.transform, false);

      CreateWorldSpaceCanvasPublic(root.transform);

      Selection.activeGameObject = root;
      Debug.Log("[EcoWaste] AR Target Bundle template created. Save as prefab under Assets/Prefabs/AR/.");
    }

    public static GameObject CreateWorldSpaceCanvasPublic(Transform parent)
    {
      var canvasGo = new GameObject("WorldSpaceCanvas");
      canvasGo.transform.SetParent(parent, false);
      canvasGo.transform.localPosition = new Vector3(0f, 0.08f, 0f);

      var canvas = canvasGo.AddComponent<Canvas>();
      canvas.renderMode = RenderMode.WorldSpace;
      canvasGo.AddComponent<CanvasScaler>();
      canvasGo.AddComponent<GraphicRaycaster>();
      canvasGo.AddComponent<WorldSpaceUISetup>();
      canvasGo.AddComponent<BillboardController>();

      var rect = canvasGo.GetComponent<RectTransform>();
      rect.sizeDelta = new Vector2(300f, 200f);
      canvasGo.transform.localScale = Vector3.one * 0.001f;

      return canvasGo;
    }

    [MenuItem("EcoWaste/Ensure EventSystem In Scene")]
    public static void EnsureEventSystem()
    {
      if (Object.FindObjectOfType<EventSystem>() != null)
      {
        Debug.Log("[EcoWaste] EventSystem already exists.");
        return;
      }

      var eventSystem = new GameObject("EventSystem");
      eventSystem.AddComponent<EventSystem>();
      eventSystem.AddComponent<StandaloneInputModule>();
      Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
    }

    [MenuItem("EcoWaste/Create Manager Root")]
    public static void CreateManagerRoot()
    {
      var managers = new GameObject("[Managers]");
      managers.AddComponent<ARSessionManager>();
      managers.AddComponent<MobilePerformanceSettings>();
      managers.AddComponent<MultiTargetPriorityController>();
      managers.AddComponent<AudioManager>();
      Undo.RegisterCreatedObjectUndo(managers, "Create Managers");
    }
  }
}

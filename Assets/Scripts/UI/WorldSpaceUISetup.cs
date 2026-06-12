using UnityEngine;
using UnityEngine.UI;

namespace EcoWaste.UI
{
  [RequireComponent(typeof(Canvas))]
  public class WorldSpaceUISetup : MonoBehaviour
  {
    [SerializeField] Vector2 canvasSizeMeters = new(0.3f, 0.2f);
    [SerializeField] float pixelsPerUnit = 10f;
    [SerializeField] string sortingLayerName = "AR_UI";
    [SerializeField] int sortingOrder = 10;

    void Reset()
    {
      ApplySettings();
    }

    void Awake()
    {
      ApplySettings();
    }

    void ApplySettings()
    {
      var canvas = GetComponent<Canvas>();
      canvas.renderMode = RenderMode.WorldSpace;

      var scaler = GetComponent<CanvasScaler>();
      if (scaler == null)
        scaler = gameObject.AddComponent<CanvasScaler>();
      scaler.dynamicPixelsPerUnit = pixelsPerUnit;
      scaler.referencePixelsPerUnit = 100f;

      if (GetComponent<GraphicRaycaster>() == null)
        gameObject.AddComponent<GraphicRaycaster>();

      var rect = GetComponent<RectTransform>();
      rect.sizeDelta = canvasSizeMeters * 1000f;
      transform.localScale = Vector3.one * 0.001f;

      canvas.sortingLayerName = sortingLayerName;
      canvas.sortingOrder = sortingOrder;
    }
  }
}

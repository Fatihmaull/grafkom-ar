using UnityEngine;

namespace EcoWaste.Core
{
  public class RuntimeProfilerOverlay : MonoBehaviour
  {
    [SerializeField] bool showOverlay;
    [SerializeField] float hudRefreshSeconds = 0.5f;

    float nextRefresh;
    string hudText = string.Empty;

    void Update()
    {
      if (!showOverlay)
        return;

      if (Time.unscaledTime < nextRefresh)
        return;

      nextRefresh = Time.unscaledTime + hudRefreshSeconds;
      var fps = 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
      var memMb = System.GC.GetTotalMemory(false) / (1024f * 1024f);
      hudText = $"FPS: {fps:0}\nMem: {memMb:0} MB\nTier: {QualityTierSettings.DetectTier()}";
    }

    void OnGUI()
    {
      if (!showOverlay)
        return;

      GUI.Label(new Rect(10, 10, 280, 80), hudText);
    }
  }
}

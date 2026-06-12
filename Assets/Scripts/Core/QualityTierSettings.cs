using UnityEngine;

namespace EcoWaste.Core
{
  public enum PerformanceTier
  {
    Low,
    Mid,
    High
  }

  [CreateAssetMenu(fileName = "QualityTierSettings", menuName = "EcoWaste/Quality Tier Settings")]
  public class QualityTierSettings : ScriptableObject
  {
    public PerformanceTier tier = PerformanceTier.Mid;
    public int targetFps = 60;
    public bool enableShadows;
    public int pixelLightCount = 1;

    public void Apply()
    {
      Application.targetFrameRate = targetFps;
      QualitySettings.shadows = enableShadows ? ShadowQuality.HardOnly : ShadowQuality.Disable;
      QualitySettings.pixelLightCount = pixelLightCount;
    }

    public static PerformanceTier DetectTier()
    {
      if (SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize <= 3072)
        return PerformanceTier.Low;
      if (SystemInfo.graphicsMemorySize > 0 && SystemInfo.graphicsMemorySize >= 4096)
        return PerformanceTier.High;
      return PerformanceTier.Mid;
    }
  }
}

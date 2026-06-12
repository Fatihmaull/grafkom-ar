using UnityEngine;

namespace EcoWaste.Core
{
  public class MobilePerformanceSettings : MonoBehaviour
  {
    [SerializeField] int targetFrameRate = 60;
    [SerializeField] bool useLowTierOnLowMemory = true;
    [SerializeField] int lowMemoryThresholdMb = 3072;

    void Awake()
    {
      if (useLowTierOnLowMemory && SystemInfo.systemMemorySize > 0 &&
          SystemInfo.systemMemorySize <= lowMemoryThresholdMb)
        targetFrameRate = 30;

      Application.targetFrameRate = targetFrameRate;
      QualitySettings.vSyncCount = 0;
    }
  }
}

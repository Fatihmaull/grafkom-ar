using EcoWaste.Core;
using UnityEngine;

namespace EcoWaste.AR
{
  public class ARSceneInitializer : MonoBehaviour
  {
    [SerializeField] bool startScanningOnLoad = true;
    [SerializeField] QualityTierSettings qualityTierSettings;

    void Start()
    {
      if (qualityTierSettings != null)
        qualityTierSettings.Apply();
      else
        GetComponent<MobilePerformanceSettings>();

      if (startScanningOnLoad)
        ARSessionManager.Instance?.StartScanning();
    }
  }
}

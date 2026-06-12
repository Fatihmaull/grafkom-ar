using UnityEngine;

namespace EcoWaste.AR
{
  /// <summary>
  /// Editor/dev fallback when Vuforia is not configured. Toggle tracking with key T.
  /// </summary>
  public class SimulatedTrackableDriver : MonoBehaviour
  {
    [SerializeField] KeyCode toggleKey = KeyCode.T;
    [SerializeField] bool simulateFoundOnStart;

    CustomTrackableEventHandler handler;
    bool simulatedFound;

    void Awake()
    {
      handler = GetComponent<CustomTrackableEventHandler>();
    }

    void Start()
    {
      if (simulateFoundOnStart)
        SetSimulatedFound(true);
    }

    void Update()
    {
      if (!Input.GetKeyDown(toggleKey))
        return;

      SetSimulatedFound(!simulatedFound);
    }

    public void SetSimulatedFound(bool found)
    {
      simulatedFound = found;
      if (handler == null)
        return;

      if (found)
        handler.OnTrackingFound();
      else
        handler.OnTrackingLost();
    }
  }
}

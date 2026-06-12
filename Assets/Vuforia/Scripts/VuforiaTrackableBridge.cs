using EcoWaste.AR;
using UnityEngine;
using Vuforia;

namespace EcoWaste.VuforiaIntegration
{
  [RequireComponent(typeof(CustomTrackableEventHandler))]
  public class VuforiaTrackableBridge : DefaultObserverEventHandler
  {
    CustomTrackableEventHandler handler;

    protected override void Start()
    {
      handler = GetComponent<CustomTrackableEventHandler>();
      base.Start();
    }

    protected override void OnTrackingFound()
    {
      base.OnTrackingFound();
      handler?.OnTrackingFound();
    }

    protected override void OnTrackingLost()
    {
      base.OnTrackingLost();
      handler?.OnTrackingLost();
    }
  }
}

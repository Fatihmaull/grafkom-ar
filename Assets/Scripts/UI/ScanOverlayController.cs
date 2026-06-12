using EcoWaste.Core;
using TMPro;
using UnityEngine;

namespace EcoWaste.UI
{
  public class ScanOverlayController : MonoBehaviour
  {
    [SerializeField] GameObject scanningHint;
    [SerializeField] GameObject trackingIndicator;
    [SerializeField] GameObject lostHint;
    [SerializeField] TMP_Text debugStateText;

    void OnEnable()
    {
      if (ARSessionManager.Instance != null)
        ARSessionManager.Instance.OnStateChanged += HandleStateChanged;
      Refresh(ARSessionManager.Instance != null
        ? ARSessionManager.Instance.CurrentState
        : ARAppState.Idle);
    }

    void OnDisable()
    {
      if (ARSessionManager.Instance != null)
        ARSessionManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    void HandleStateChanged(ARAppState previous, ARAppState current) => Refresh(current);

    void Refresh(ARAppState state)
    {
      if (scanningHint != null)
        scanningHint.SetActive(state == ARAppState.Scanning);
      if (trackingIndicator != null)
        trackingIndicator.SetActive(state == ARAppState.TrackingFound || state == ARAppState.Interacting);
      if (lostHint != null)
        lostHint.SetActive(state == ARAppState.TrackingLost);

      if (debugStateText != null)
        debugStateText.text = state.ToString();
    }

    public void OnStartScanClicked() => ARSessionManager.Instance?.StartScanning();
  }
}

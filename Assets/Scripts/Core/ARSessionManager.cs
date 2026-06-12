using System;
using UnityEngine;

namespace EcoWaste.Core
{
  public class ARSessionManager : MonoBehaviour
  {
    public static ARSessionManager Instance { get; private set; }

    [SerializeField] bool logStateTransitions = true;

    public ARAppState CurrentState { get; private set; } = ARAppState.Idle;
    public event Action<ARAppState, ARAppState> OnStateChanged;

    void Awake()
    {
      if (Instance != null && Instance != this)
      {
        Destroy(gameObject);
        return;
      }

      Instance = this;
      DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
      if (Instance == this)
        Instance = null;
    }

    public void SetState(ARAppState newState)
    {
      if (CurrentState == newState)
        return;

      var previous = CurrentState;
      CurrentState = newState;

      if (logStateTransitions)
        Debug.Log($"[ARSessionManager] {previous} -> {newState}");

      OnStateChanged?.Invoke(previous, newState);
    }

    public void StartScanning()
    {
      SetState(ARAppState.Scanning);
    }

    public void EnterInteracting()
    {
      if (CurrentState == ARAppState.TrackingFound)
        SetState(ARAppState.Interacting);
    }

    public void ExitInteracting()
    {
      if (CurrentState == ARAppState.Interacting)
        SetState(ARAppState.TrackingFound);
    }
  }
}

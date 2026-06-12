using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EcoWaste.AR
{
  public class MultiTargetPriorityController : MonoBehaviour
  {
    public static MultiTargetPriorityController Instance { get; private set; }

    [SerializeField] Camera arCamera;

    readonly HashSet<CustomTrackableEventHandler> trackedHandlers = new();
    CustomTrackableEventHandler currentWinner;

    void Awake()
    {
      if (Instance != null && Instance != this)
      {
        Destroy(gameObject);
        return;
      }

      Instance = this;
      if (arCamera == null)
        arCamera = Camera.main;
    }

    void OnDestroy()
    {
      if (Instance == this)
        Instance = null;
    }

    public bool RegisterFound(CustomTrackableEventHandler handler)
    {
      trackedHandlers.Add(handler);
      return ApplyWinner(handler);
    }

    public void UnregisterFound(CustomTrackableEventHandler handler)
    {
      trackedHandlers.Remove(handler);
      if (currentWinner == handler)
      {
        currentWinner = null;
        PromoteBestCandidate();
      }
    }

    bool ApplyWinner(CustomTrackableEventHandler candidate)
    {
      var winner = SelectBestHandler();
      if (winner != currentWinner)
      {
        currentWinner?.ForceHide();
        currentWinner = winner;
      }

      return currentWinner == candidate;
    }

    void PromoteBestCandidate()
    {
      currentWinner = SelectBestHandler();
      currentWinner?.PromoteToWinner();
    }

    CustomTrackableEventHandler SelectBestHandler()
    {
      if (trackedHandlers.Count == 0)
        return null;

      return trackedHandlers
        .OrderBy(h => h.GetScreenCenterDistance(arCamera))
        .First();
    }
  }
}

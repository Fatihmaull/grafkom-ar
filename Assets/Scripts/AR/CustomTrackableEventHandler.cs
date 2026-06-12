using EcoWaste.Core;
using EcoWaste.Data;
using EcoWaste.UI;
using UnityEngine;

namespace EcoWaste.AR
{
  public class CustomTrackableEventHandler : MonoBehaviour, ITrackableListener
  {
    public const float DefaultGraceDuration = 1.75f;

    [SerializeField] WasteCategoryData categoryData;
    [SerializeField] GameObject contentRoot;
    [SerializeField] float graceDuration = DefaultGraceDuration;

    float lostGraceTimer;
    bool isTracking;
    CategoryContentController contentController;

    public WasteCategoryData CategoryData => categoryData;
    public bool IsTracking => isTracking;

    void Awake()
    {
      if (contentRoot != null)
      {
        contentController = contentRoot.GetComponent<CategoryContentController>();
        contentRoot.SetActive(false);
      }
    }

    public void OnTrackingFound()
    {
      isTracking = true;
      lostGraceTimer = 0f;

      if (MultiTargetPriorityController.Instance != null &&
          !MultiTargetPriorityController.Instance.RegisterFound(this))
        return;

      ShowContent();
    }

    public void PromoteToWinner()
    {
      if (!isTracking)
        return;
      ShowContent();
    }

    void ShowContent()
    {
      if (contentRoot != null)
        contentRoot.SetActive(true);

      ARSessionManager.Instance?.SetState(ARAppState.TrackingFound);
      contentController?.Initialize(categoryData);
    }

    public void OnTrackingLost()
    {
      if (!isTracking)
        return;

      isTracking = false;
      MultiTargetPriorityController.Instance?.UnregisterFound(this);
    }

    void Update()
    {
      if (isTracking || contentRoot == null || !contentRoot.activeSelf)
        return;

      lostGraceTimer += Time.deltaTime;
      if (lostGraceTimer < graceDuration)
        return;

      contentRoot.SetActive(false);
      ARSessionManager.Instance?.SetState(ARAppState.TrackingLost);
    }

    public void ForceHide()
    {
      isTracking = false;
      lostGraceTimer = graceDuration;
      if (contentRoot != null)
        contentRoot.SetActive(false);
    }

    public float GetScreenCenterDistance(Camera camera)
    {
      if (camera == null)
        return float.MaxValue;

      var screenPoint = camera.WorldToViewportPoint(transform.position);
      var dx = screenPoint.x - 0.5f;
      var dy = screenPoint.y - 0.5f;
      return dx * dx + dy * dy;
    }
  }
}

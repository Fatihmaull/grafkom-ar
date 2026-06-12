using UnityEngine;

namespace EcoWaste.UI
{
  public class BillboardController : MonoBehaviour
  {
    [SerializeField] Transform target;
    [SerializeField] float rotationSpeed = 8f;
    [SerializeField] bool yawOnly = true;

    Camera mainCamera;
    bool enabledBillboard = true;

    void Awake()
    {
      if (target == null)
        target = transform;
      mainCamera = Camera.main;
    }

    void LateUpdate()
    {
      if (!enabledBillboard || mainCamera == null)
        return;

      var direction = mainCamera.transform.position - target.position;
      if (yawOnly)
        direction.y = 0f;

      if (direction.sqrMagnitude < 0.0001f)
        return;

      var lookRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
      target.rotation = Quaternion.Slerp(target.rotation, lookRotation, rotationSpeed * Time.deltaTime);
    }

    public void SetEnabled(bool value) => enabledBillboard = value;
  }
}

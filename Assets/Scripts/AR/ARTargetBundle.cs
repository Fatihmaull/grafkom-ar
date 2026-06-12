using UnityEngine;

namespace EcoWaste.AR
{
  public class ARTargetBundle : MonoBehaviour
  {
    [SerializeField] Transform modelRoot;
    [SerializeField] Transform anchorOffset;
    [SerializeField] Vector3 defaultUiOffset = new(0f, 0.08f, 0f);

    public Transform ModelRoot => modelRoot;
    public Transform AnchorOffset => anchorOffset != null ? anchorOffset : transform;

    void Reset()
    {
      if (anchorOffset == null)
      {
        var offsetGo = new GameObject("AnchorOffset");
        offsetGo.transform.SetParent(transform, false);
        offsetGo.transform.localPosition = defaultUiOffset;
        anchorOffset = offsetGo.transform;
      }
    }

    public void SetModelInstance(GameObject modelInstance)
    {
      if (modelRoot == null || modelInstance == null)
        return;

      modelInstance.transform.SetParent(modelRoot, false);
    }
  }
}

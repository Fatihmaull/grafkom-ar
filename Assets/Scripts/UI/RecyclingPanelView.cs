using EcoWaste.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EcoWaste.UI
{
  public class RecyclingPanelView : MonoBehaviour
  {
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text instructionsText;
    [SerializeField] Image[] stepImages;

    public void Bind(WasteCategoryData data)
    {
      if (data == null)
        return;

      if (titleText != null)
        titleText.text = $"Daur Ulang — {data.displayNameID}";
      if (instructionsText != null)
        instructionsText.text = data.recyclingInstructions;

      if (stepImages == null)
        return;

      for (var i = 0; i < stepImages.Length; i++)
      {
        var image = stepImages[i];
        if (image == null)
          continue;

        var hasSprite = data.recyclingSteps != null && i < data.recyclingSteps.Length &&
                        data.recyclingSteps[i] != null;
        image.sprite = hasSprite ? data.recyclingSteps[i] : null;
        image.enabled = hasSprite;
      }
    }
  }
}

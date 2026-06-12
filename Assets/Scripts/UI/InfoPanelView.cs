using EcoWaste.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EcoWaste.UI
{
  public class InfoPanelView : MonoBehaviour
  {
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text durationText;
    [SerializeField] Image illustrationImage;

    public void Bind(WasteCategoryData data)
    {
      if (data == null)
        return;

      if (titleText != null)
        titleText.text = data.displayNameID;
      if (descriptionText != null)
        descriptionText.text = data.infoDescription;
      if (durationText != null)
        durationText.text = $"Durasi penguraian: {data.decompositionDuration}";

      if (illustrationImage != null)
      {
        illustrationImage.sprite = data.infoIllustration;
        illustrationImage.enabled = data.infoIllustration != null;
      }
    }
  }
}

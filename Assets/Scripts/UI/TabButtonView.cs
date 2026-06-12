using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EcoWaste.UI
{
  public class TabButtonView : MonoBehaviour
  {
    [SerializeField] TabId tabId;
    [SerializeField] Button button;
    [SerializeField] Image background;
    [SerializeField] Image underline;
    [SerializeField] TMP_Text label;
    [SerializeField] Color activeColor = new(0.2f, 0.65f, 0.35f, 1f);
    [SerializeField] Color inactiveColor = new(0.85f, 0.85f, 0.85f, 1f);

    public TabId TabId => tabId;

    public void Setup(TabPanelController controller)
    {
      if (button == null)
        button = GetComponent<Button>();
      button.onClick.AddListener(() => controller.SelectTab(tabId));
    }

    public void SetActiveVisual(bool isActive)
    {
      if (background != null)
        background.color = isActive ? activeColor : inactiveColor;
      if (underline != null)
        underline.enabled = isActive;
      if (label != null)
        label.fontStyle = isActive ? FontStyles.Bold : FontStyles.Normal;
    }
  }
}

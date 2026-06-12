using System;
using EcoWaste.Core;
using UnityEngine;

namespace EcoWaste.UI
{
  public class TabPanelController : MonoBehaviour
  {
    [SerializeField] GameObject[] panels = new GameObject[3];
    [SerializeField] TabButtonView[] tabButtons;
    [SerializeField] float debounceSeconds = 0.15f;

    TabId activeTab = TabId.Info;
    float lastSwitchTime = -1f;

    public event Action<TabId> OnTabSelected;

    void Awake()
    {
      foreach (var button in tabButtons)
        button.Setup(this);
      ResetToInfoTab();
    }

    public void ResetToInfoTab() => SelectTab(TabId.Info, true);

    public void SelectTab(TabId tab)
    {
      SelectTab(tab, false);
    }

    void SelectTab(TabId tab, bool force)
    {
      if (!force)
      {
        if (tab == activeTab)
          return;
        if (Time.unscaledTime - lastSwitchTime < debounceSeconds)
          return;
      }

      lastSwitchTime = Time.unscaledTime;
      panels[(int)activeTab].SetActive(false);
      activeTab = tab;
      panels[(int)activeTab].SetActive(true);
      RefreshTabButtonVisuals();
      OnTabSelected?.Invoke(activeTab);

      if (activeTab == TabId.Quiz)
        ARSessionManager.Instance?.EnterInteracting();
      else if (ARSessionManager.Instance?.CurrentState == ARAppState.Interacting)
        ARSessionManager.Instance.ExitInteracting();
    }

    void RefreshTabButtonVisuals()
    {
      foreach (var button in tabButtons)
        button.SetActiveVisual(button.TabId == activeTab);
    }
  }
}

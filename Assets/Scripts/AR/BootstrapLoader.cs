using EcoWaste.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EcoWaste.AR
{
  public class BootstrapLoader : MonoBehaviour
  {
    [SerializeField] string mainSceneName = "MainAR";
    [SerializeField] bool autoStartScanning = true;

    void Start()
    {
      if (SceneManager.GetActiveScene().name == mainSceneName)
        return;

      SceneManager.LoadSceneAsync(mainSceneName, LoadSceneMode.Single);
    }

    public void OnMainSceneLoaded()
    {
      if (!autoStartScanning)
        return;
      ARSessionManager.Instance?.StartScanning();
    }
  }
}

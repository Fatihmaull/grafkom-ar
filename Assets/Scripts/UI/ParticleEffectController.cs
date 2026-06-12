using UnityEngine;

namespace EcoWaste.UI
{
  public class ParticleEffectController : MonoBehaviour
  {
    [SerializeField] ParticleSystem particleSystem;

    void Awake()
    {
      if (particleSystem == null)
        particleSystem = GetComponent<ParticleSystem>();
      Stop();
    }

    public void Play()
    {
      if (particleSystem == null)
        return;
      particleSystem.gameObject.SetActive(true);
      particleSystem.Play();
    }

    public void Stop()
    {
      if (particleSystem == null)
        return;
      particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
      particleSystem.gameObject.SetActive(false);
    }
  }
}

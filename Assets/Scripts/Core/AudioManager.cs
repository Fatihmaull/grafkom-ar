using UnityEngine;

namespace EcoWaste.Core
{
  public class AudioManager : MonoBehaviour
  {
    public static AudioManager Instance { get; private set; }

    [SerializeField] AudioSource sfxSource;

    void Awake()
    {
      if (Instance != null && Instance != this)
      {
        Destroy(gameObject);
        return;
      }

      Instance = this;
    }

    public void PlaySfx(AudioClip clip)
    {
      if (clip == null || sfxSource == null)
        return;
      sfxSource.PlayOneShot(clip);
    }
  }
}

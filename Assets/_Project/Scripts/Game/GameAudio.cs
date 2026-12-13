using UnityEngine;

public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance;

    public AudioClip clickClip;
    public float clickVolume = 0.8f;
    public AudioClip coinClip;
    public float coinVolume = 0.8f;
    public float coinPitchVariation = 0.05f;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayClick()
    {
        if (!GameSettings.SoundOn)
            return;

        audioSource.pitch = 1f;
        audioSource.PlayOneShot(clickClip, clickVolume);
    }

    public void PlayCoin()
    {
        if (!GameSettings.SoundOn)
            return;

        audioSource.pitch = 1f + Random.Range(-coinPitchVariation, coinPitchVariation);
        audioSource.PlayOneShot(coinClip, coinVolume);
    }
}

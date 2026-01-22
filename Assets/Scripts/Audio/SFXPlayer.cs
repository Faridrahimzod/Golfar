using UnityEngine;

public class SFXPlayer : MonoBehaviour
{
    public static SFXPlayer Instance { get; private set; }

    [SerializeField] private AudioSource source;
    [Header("Clips")]
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip holeClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (source == null) source = GetComponent<AudioSource>();
    }

    public void PlayHit(float volume = 1f)
    {
        if (source != null && hitClip != null)
            source.PlayOneShot(hitClip, volume);
    }

    public void PlayHole(float volume = 1f)
    {
        if (source != null && holeClip != null)
            source.PlayOneShot(holeClip, volume);
    }
}

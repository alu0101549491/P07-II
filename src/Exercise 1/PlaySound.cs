using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public SoundPlayNotifier notifier;
    private AudioSource audioSource;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        notifier.onPlaySound += Play;
    }

    void Play()
    {
        audioSource.Play();
    }
    
}

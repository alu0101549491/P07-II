using UnityEngine;

public class Speaker : MonoBehaviour
{
    public Recorder notifier;
    void Start()
    {
        notifier.OnReproduceAudio += Reproduce;
    }

    void Reproduce(AudioClip clip)
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.Play();
    }
}

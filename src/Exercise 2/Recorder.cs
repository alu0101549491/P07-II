using UnityEngine;

public class Recorder : MonoBehaviour
{
    public delegate void ReproduceAudio(AudioClip clip);
    public event ReproduceAudio OnReproduceAudio;

    private AudioSource audioSource;
    private string device;
    private bool isRecording = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        device = Microphone.devices.Length > 0 ? Microphone.devices[0] : null;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (isRecording) return;
            Debug.Log("RECORDING...");
            isRecording = true;

            audioSource.clip = Microphone.Start(device, false, 10, 44100);
        }

        if (Input.GetKeyUp(KeyCode.R))
        {
            if (!isRecording) return;
            Debug.Log("STOP RECORDING");
            isRecording = false;

            Microphone.End(device);

            OnReproduceAudio?.Invoke(audioSource.clip);
        }
    }
}

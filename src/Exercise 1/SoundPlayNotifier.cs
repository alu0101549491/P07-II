using UnityEngine;

public class SoundPlayNotifier : MonoBehaviour
{
    public delegate void playSound();
    public event playSound onPlaySound;
    
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Soldier"))
        {
            onPlaySound?.Invoke();
        }
    }
}

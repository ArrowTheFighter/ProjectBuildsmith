using UnityEngine;

public class RailGrindAudioController : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;

    public void PlaySound()
    {
        audioSource.Play();
    }

    public void StopSound()
    {
        audioSource.Stop();
    }
}

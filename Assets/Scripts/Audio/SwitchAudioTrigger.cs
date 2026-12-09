using UnityEngine;

public class SwitchAudioTrigger : MonoBehaviour
{
    public AudioClip audioClip;
    float lastTimeActivated;
    bool hasBeenActivated;

    void OnTriggerEnter(Collider other)
    {
        if( other.tag == "Player")
        {
            if (hasBeenActivated && Time.time - 20 < lastTimeActivated) return;
            ScriptRefrenceSingleton.instance.musicManager.SwitchMusic(audioClip);
            lastTimeActivated = Time.time;
            hasBeenActivated = true;
        }
    }
}

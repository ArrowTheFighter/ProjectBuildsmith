using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    [SerializeField] AudioSource audioSourceA;
    [SerializeField] AudioSource audioSourceB;
    AudioSource currentSource;
    [SerializeField] AudioClip startingMusic;
    [SerializeField] float fadeDuration = 1;
    [SerializeField] float maxVolume;
    bool isFading;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSourceA.clip = startingMusic;
        currentSource = audioSourceA;
        audioSourceA.Play();
    }

    public void SwitchMusic(AudioClip audioClip)
    {
        AudioSource nextSource = getInactiveSource();
        nextSource.clip = audioClip;
        nextSource.volume = 0;
        nextSource.Play();
        StartCoroutine(fadeSources(currentSource,nextSource));
    }

    IEnumerator fadeSources(AudioSource _currentSource,AudioSource nextSource)
    {
        if(isFading) yield break;
        isFading = true;
        float progress = 0;
        while(progress <= fadeDuration)
        {
            progress += Time.deltaTime;
            _currentSource.volume = Mathf.Lerp(maxVolume,0,progress / fadeDuration);
            nextSource.volume = Mathf.Lerp(0, maxVolume, progress / fadeDuration);
            yield return null;
        }
        _currentSource.Stop();
        currentSource = _currentSource;
        isFading = false;
    }

    AudioSource getInactiveSource()
    {
        if(currentSource == audioSourceA)
        {
            return audioSourceB;
        }else
        {
            return audioSourceA;
        }
    }
}

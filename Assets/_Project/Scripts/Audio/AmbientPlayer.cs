using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientPlayer : MonoBehaviour
{
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void SetClip(AudioClip clip)
    {
        _audioSource.clip = clip;
    }

    public void Play()
    {
        _audioSource.Play();
    }

    public void Stop()
    {
        _audioSource.Stop();
    }

    public float Volume
    {
        get => _audioSource.volume;
        set => _audioSource.volume = value;
    }
}
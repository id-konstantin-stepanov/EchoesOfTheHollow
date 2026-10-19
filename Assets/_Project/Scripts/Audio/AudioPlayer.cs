using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class AudioPlayer : MonoBehaviour
{
    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void Play(SoundData soundData, AudioMixerGroup mixerGroup)
    {
        AudioClip clip = soundData.GetRandomClip();
        if (clip == null) return;

        _audioSource.clip = clip;
        _audioSource.volume = soundData.GetRandomVolume();
        _audioSource.pitch = soundData.GetRandomPitch();
        _audioSource.outputAudioMixerGroup = mixerGroup;
        _audioSource.spatialBlend = soundData.Is3D ? 1f : 0f;
        _audioSource.loop = soundData.Loop;
        _audioSource.Play();
    }

    public bool IsPlaying()
    {
        return _audioSource.isPlaying;
    }
}
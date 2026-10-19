using UnityEngine;
using UnityEngine.Audio;
using static SoundData;

[CreateAssetMenu(fileName = "AudioMixerSettings", menuName = "Audio/Mixer Settings")]
public class AudioMixerSettings : ScriptableObject
{
    [Header("Mixer")]
    [SerializeField] private AudioMixer _audioMixer;

    [Header("Groups")]
    [SerializeField] private AudioMixerGroup _musicGroup;
    [SerializeField] private AudioMixerGroup _ambientGroup;
    [SerializeField] private AudioMixerGroup _sfxGroup;
    [SerializeField] private AudioMixerGroup _voiceGroup;

    public AudioMixer Mixer => _audioMixer;

    public AudioMixerGroup GetGroup(AudioChannel channel)
    {
        return channel switch
        {
            AudioChannel.Music => _musicGroup,
            AudioChannel.Ambient => _ambientGroup,
            AudioChannel.SFX => _sfxGroup,
            _ => _voiceGroup
        };
    }
}
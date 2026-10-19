using UnityEngine;

[CreateAssetMenu(fileName = "SoundData", menuName = "Audio/Sound Data")]
public class SoundData : ScriptableObject
{
    [Header("Clips")]
    [SerializeField] private AudioClip[] _clips;

    [Header("Volume")]
    [SerializeField] private Vector2 _volumeRange = new Vector2(0.9f, 1f);

    [Header("Pitch")]
    [SerializeField] private Vector2 _pitchRange = new Vector2(0.95f, 1.05f);

    [Header("Spatial Blend")]
    [SerializeField] private bool _is3D = true;

    [Header("Loop")]
    [SerializeField] private bool _loop;

    [Header("Audio Channel")]
    [SerializeField] private AudioChannel _channel = AudioChannel.SFX;

    public bool Is3D => _is3D;
    public bool Loop => _loop;
    public AudioChannel Channel => _channel;

    public enum AudioChannel
    {
        Music,
        Ambient,
        SFX,
        Voice
    }

    public AudioClip GetRandomClip()
    {
        if (_clips == null || _clips.Length == 0) return null;

        return _clips[Random.Range(0, _clips.Length)];
    }

    public float GetRandomVolume()
    {
        return Random.Range(_volumeRange.x, _volumeRange.y);
    }

    public float GetRandomPitch()
    {
        return Random.Range(_pitchRange.x, _pitchRange.y);
    }
}
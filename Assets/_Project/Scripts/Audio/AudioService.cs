using System.Collections.Generic;
using UnityEngine.Audio;
using Zenject;

public class AudioService : IInitializable, ITickable
{
    private readonly SignalBus _signalBus;
    private readonly AudioPlayerPool _pool;
    private readonly List<AudioPlayer> _activePlayers = new();
    private readonly AudioMixerSettings _audioMixerSettings;

    public AudioService(SignalBus signalBus, AudioPlayerPool pool, AudioMixerSettings audioMixerSettings)
    {
        _signalBus = signalBus;
        _pool = pool;
        _audioMixerSettings = audioMixerSettings;
    }

    public void Initialize()
    {
        _signalBus.Subscribe<PlaySoundSignal>(OnPlaySound);
    }

    public void Tick()
    {
        for (int i = _activePlayers.Count - 1; i >= 0; i--)
        {
            AudioPlayer player = _activePlayers[i];
            if (player.IsPlaying()) continue;
            _activePlayers.RemoveAt(i);
            _pool.Despawn(player);
        }
    }

    private void OnPlaySound(PlaySoundSignal signal)
    {
        if (signal.Sound == null) return;

        AudioPlayer player = _pool.Spawn();
        player.transform.position = signal.Position;
        AudioMixerGroup mixerGroup = _audioMixerSettings.GetGroup(signal.Sound.Channel);
        player.Play(signal.Sound, mixerGroup);
        _activePlayers.Add(player);
    }
}
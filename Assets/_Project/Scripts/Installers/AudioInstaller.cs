using UnityEngine;
using Zenject;

public class AudioInstaller : MonoInstaller
{
    [Header("Pool")]
    [SerializeField] private AudioPlayer _audioPlayerPrefab;

    [Header("Settings")]
    [SerializeField] private AudioMixerSettings _audioMixerSettings;

    public override void InstallBindings()
    {
        InstallSignals();
        InstallPools();
        InstallServices();
        InstallSettings();
    }

    private void InstallSignals()
    {
        Container.DeclareSignal<PlaySoundSignal>();
        Container.DeclareSignal<PlayAmbientSignal>();
    }

    private void InstallPools()
    {
        Container.BindMemoryPool<AudioPlayer, AudioPlayerPool>().FromComponentInNewPrefab(_audioPlayerPrefab).UnderTransformGroup("Audio Pool");
    }

    private void InstallServices()
    {
        Container.BindInterfacesAndSelfTo<AudioService>().AsSingle();
    }

    private void InstallSettings()
    {
        Container.Bind<AudioMixerSettings>().FromInstance(_audioMixerSettings).AsSingle();
    }
}
using UnityEngine;
using Zenject;

public class PlayerInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.Bind<IInputService>().To<PlayerInputHandler>().AsSingle();
        Container.Bind<PlayerGroundChecker>().FromComponentSibling().AsSingle();
        Container.Bind<PlayerGravity>().FromComponentSibling().AsSingle();
        Container.Bind<PlayerCrouch>().FromComponentSibling().AsSingle();
        Container.Bind<Transform>().WithId("PlayerTransform").FromInstance(transform).AsSingle();
    }
}
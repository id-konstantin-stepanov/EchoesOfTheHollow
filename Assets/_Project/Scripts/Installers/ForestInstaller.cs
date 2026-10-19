using UnityEngine;
using Zenject;

public class ForestInstaller : MonoInstaller
{
    [SerializeField] private InteractionUI _interactionUI;
    [SerializeField] private ItemTooltip _tooltip;
    [SerializeField] private MonologueView _monologueView;
    [SerializeField] private NoteReaderWindow _noteReaderWindow;

    public override void InstallBindings()
    {
        Container.Bind<InteractionUI>().FromInstance(_interactionUI).AsSingle();
        Container.Bind<ItemTooltip>().FromInstance(_tooltip).AsSingle();
        Container.Bind<MonologueView>().FromInstance(_monologueView).AsSingle();
        Container.Bind<NoteReaderWindow>().FromInstance(_noteReaderWindow).AsSingle();
        Container.Bind<CoroutineRunner>().FromNewComponentOnNewGameObject().WithGameObjectName("CoroutineRunner").AsSingle();

        Container.BindInterfacesAndSelfTo<MonologueService>().AsSingle();
    }
}
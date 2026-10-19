using Zenject;

public class ProjectInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        InstallSignalBus();
        InstallSignals();
        InstallServices();
        InstallFactories();
        InstallPools();
    }

    private void InstallSignalBus()
    {
        SignalBusInstaller.Install(Container);
    }

    private void InstallSignals()
    {
        Container.DeclareSignal<InventoryChangedSignal>();
        Container.DeclareSignal<PuzzleSolvedSignal>();
        Container.DeclareSignal<MonologueSignal>();
        Container.DeclareSignal<NoteCollectedSignal>();
        Container.DeclareSignal<BatteryChangedSignal>();
        Container.DeclareSignal<PowerChangedSignal>();
    }

    private void InstallServices()
    {
        Container.Bind<PuzzleConditionChecker>().AsSingle();
        Container.Bind<PuzzleContext>().AsSingle();
        Container.Bind<SceneLoader>().AsSingle().NonLazy();
        Container.Bind<PowerService>().AsSingle();
        Container.Bind<IInventoryService>().To<InventoryService>().AsSingle();
        Container.Bind<IJournalService>().To<JournalService>().AsSingle();
    }

    private void InstallFactories()
    {

    }

    private void InstallPools()
    {

    }
}
using Zenject;

public class PowerService
{
    private readonly SignalBus _signalBus;
    public bool IsPowered { get; private set; }

    public PowerService(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    public void EnablePower()
    {
        if (IsPowered) return;

        IsPowered = true;
        _signalBus.Fire(new PowerChangedSignal{ IsPowered = true });
    }
}
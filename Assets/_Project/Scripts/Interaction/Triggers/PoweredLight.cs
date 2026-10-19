using UnityEngine;
using Zenject;

[RequireComponent(typeof(Light))]
public class PoweredLight : MonoBehaviour
{
    private Light _light;
    private SignalBus _signalBus;

    [Inject]
    public void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    private void Awake()
    {
        _light = GetComponent<Light>();
        _light.enabled = false;
    }

    private void OnEnable()
    {
        _signalBus.Subscribe<PowerChangedSignal>(OnPowerChanged);
    }

    private void OnDisable()
    {
        _signalBus.Unsubscribe<PowerChangedSignal>(OnPowerChanged);
    }

    private void OnPowerChanged(PowerChangedSignal signal)
    {
        _light.enabled = signal.IsPowered;
    }
}
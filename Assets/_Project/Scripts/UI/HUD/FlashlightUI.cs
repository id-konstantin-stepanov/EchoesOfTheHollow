using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class FlashlightUI : MonoBehaviour
{
    [SerializeField] private Image _fill;
    private SignalBus _signalBus;

    [Inject]
    public void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    private void OnEnable()
    {
        _signalBus.Subscribe<BatteryChangedSignal>(OnBatteryChanged);
    }

    private void OnDisable()
    {
        _signalBus.Unsubscribe<BatteryChangedSignal>(OnBatteryChanged);
    }

    private void OnBatteryChanged(BatteryChangedSignal signal)
    {
        _fill.fillAmount = signal.Current / signal.Max;
    }
}
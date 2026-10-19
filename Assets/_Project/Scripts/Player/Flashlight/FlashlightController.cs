using UnityEngine;
using Zenject;

public class FlashlightController : MonoBehaviour
{
    [Header("Main Settings")]
    [SerializeField] private Light _light;
    [SerializeField] private FlashlightConfig _config;
    [SerializeField] private string _requiredItemId;

    [Header("Audio")]
    [SerializeField] SoundData _flashlightOnSound;
    [SerializeField] SoundData _flashlightOffSound;

    private IInputService _input;
    private IInventoryService _inventory;
    private SignalBus _signalBus;

    private FlashlightFlicker _flicker;
    private FlashlightBattery _battery;
    private bool _isEnabled;

    [Inject]
    public void Construct(IInputService input, IInventoryService inventory, SignalBus signalBus)
    {
        _input = input;
        _inventory = inventory;
        _signalBus = signalBus;
    }

    private void Awake()
    {
        _flicker = new FlashlightFlicker(_light);
        _battery = new FlashlightBattery(_config);
        _light.intensity = _config.intensity;
        NotifyBatteryChanged();
    }

    private void Update()
    {
        HandleInput();
        TryReloadBattery();
        UpdateBattery();
    }

    private void HandleInput()
    {
        if (!_input.IsFlashlightPressed) return;
        if (_battery.IsEmpty) return;

        _isEnabled = !_isEnabled;
        _light.enabled = _isEnabled;

        _signalBus.Fire(new PlaySoundSignal { Sound = _isEnabled ? _flashlightOnSound : _flashlightOffSound });
    }

    private void UpdateBattery()
    {
        if (!_isEnabled) return;

        _battery.Drain(Time.deltaTime);
        NotifyBatteryChanged();

        if (_battery.IsLow)
        {
            _flicker.Tick();
        }

        if (_battery.IsEmpty)
        {
            _light.enabled = false;
            _isEnabled = false;
        }
    }

    private void TryReloadBattery()
    {
        if (!_input.IsReloadBatteryPressed) return;
        if (!_inventory.Contains(_requiredItemId)) return;

        _inventory.Remove(_requiredItemId);
        _battery.Recharge();
        NotifyBatteryChanged();
    }

    private void NotifyBatteryChanged()
    {
        _signalBus.Fire(new BatteryChangedSignal{ Current = _battery.Charge, Max = _config.maxCharge});
    }
}
using UnityEngine;

public class FlashlightBattery
{
    private readonly FlashlightConfig _config;
    public float Charge { get; private set; }

    public FlashlightBattery(FlashlightConfig config)
    {
        _config = config;
        Charge = config.maxCharge;
    }

    public void Drain(float deltaTime)
    {
        Charge -= _config.drainPerSecond * deltaTime;
        Charge = Mathf.Max(0f, Charge);
    }

    public void Recharge()
    {
        Charge = _config.maxCharge;
    }

    public bool IsEmpty => Charge <= 0f;
    public bool IsLow => Charge <= _config.lowBatteryThreshold;
}
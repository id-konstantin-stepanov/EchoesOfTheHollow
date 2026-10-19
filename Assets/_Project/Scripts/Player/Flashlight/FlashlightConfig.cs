using UnityEngine;

[CreateAssetMenu(fileName = "FlashlightConfig", menuName = "Game/Flashlight/Config")]
public class FlashlightConfig : ScriptableObject
{
    [Header("Battery")]
    public float maxCharge = 100f;
    public float drainPerSecond = 1f;

    [Header("Low Battery")]
    public float lowBatteryThreshold = 20f;

    [Header("Light")]
    public float intensity = 3f;
}
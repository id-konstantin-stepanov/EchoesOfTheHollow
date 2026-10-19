using UnityEngine;

public class FlashlightFlicker
{
    private readonly Light _light;
    private float _timer;

    public FlashlightFlicker(Light light)
    {
        _light = light;
    }

    public void Tick()
    {
        _timer -= Time.deltaTime;

        if (_timer > 0f) return;

        _timer = Random.Range(0.05f, 0.25f);
        _light.enabled = Random.value > 0.15f;
    }
}
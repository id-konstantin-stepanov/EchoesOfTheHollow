using UnityEngine;
using Zenject;

public class AmbientZone : MonoBehaviour
{
    [SerializeField] private SoundData _ambient;

    private SignalBus _signalBus;

    [Inject]
    public void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _signalBus.Fire(new PlayAmbientSignal { Sound = _ambient });
    }
}
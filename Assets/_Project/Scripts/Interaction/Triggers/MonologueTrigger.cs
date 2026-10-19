using UnityEngine;
using Zenject;

public class MonologueTrigger : MonoBehaviour
{
    [SerializeField] private MonologueLine _line;
    [SerializeField] private bool _oneShot = true;

    private SignalBus _signalBus;
    private bool _used;

    [Inject]
    public void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_used) return;
        if (!other.CompareTag("Player")) return;

        _signalBus.Fire(new MonologueSignal{Line = _line});

        if (_oneShot)
        {
            _used = true;
        }
    }
}
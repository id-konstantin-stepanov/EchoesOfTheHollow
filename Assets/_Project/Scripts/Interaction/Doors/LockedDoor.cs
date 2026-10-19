using UnityEngine;
using Zenject;

public class LockedDoor : MonoBehaviour, IInteractable
{
    [Header("Door")]
    [SerializeField] private Door _door;
    [SerializeField] private ConditionData _condition;
    [SerializeField] private MonologueLine _lockedLine;

    [Header("Audio")]
    [SerializeField] private SoundData _lockedSound;

    private PuzzleConditionChecker _checker;
    private SignalBus _signalBus;
    private bool _isUnlocked;

    [Inject]
    public void Construct(PuzzleConditionChecker checker, SignalBus signalBus)
    {
        _checker = checker;
        _signalBus = signalBus;
    }

    public string GetPrompt()
    {
        if (_isUnlocked)
        {
            return _door.IsOpen ? "Close Door" : "Open Door";
        }
        return "Unlock Door";
    }

    public void Interact()
    {
        if (_isUnlocked)
        {
            _door.Toggle();
            return;
        }

        if (_checker.Check(_condition))
        {
            Unlock();
            _door.Toggle();
            return;
        }

        _signalBus.Fire(new PlaySoundSignal{ Sound = _lockedSound, Position = transform.position });
        _signalBus.Fire(new MonologueSignal{ Line = _lockedLine });
    }

    private void Unlock()
    {
        _isUnlocked = true;
    }
}
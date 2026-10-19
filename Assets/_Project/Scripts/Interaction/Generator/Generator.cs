using UnityEngine;
using Zenject;

public class Generator : MonoBehaviour, IInteractable
{
    [Header("Power Settings")]
    [SerializeField] private ConditionData _startCondition;
    
    [Header("Audio")]
    [SerializeField] private SoundData _generatorStartSound;

    private PuzzleConditionChecker _checker;
    private PowerService _power;
    private SignalBus _signalBus;

    [Inject]
    public void Construct(PuzzleConditionChecker checker, PowerService power, SignalBus signalBus)
    {
        _checker = checker;
        _power = power;
        _signalBus = signalBus;
    }

    public string GetPrompt()
    {
        return "Start Generator";
    }

    public void Interact()
    {
        if (!_checker.Check(_startCondition)) return;

        _signalBus.Fire(new PlaySoundSignal { Sound = _generatorStartSound, Position = transform.position });
        _power.EnablePower();
    }
}
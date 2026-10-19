using System.Collections;
using UnityEngine;
using Zenject;

public class Door : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _pivot;

    [Header("Settings")]
    [SerializeField] private float _openAngle = 90f;
    [SerializeField] private float _openDuration = 1f;
    [SerializeField] private bool _autoDetectDirection = true;
    [SerializeField] private bool _invertDirection;

    [Header("Audio")]
    [SerializeField] private SoundData _openSound;
    [SerializeField] private SoundData _closeSound;

    private SignalBus _signalBus;   
    private Transform _playerTransform;
    private Coroutine _animationCoroutine;
    private float _currentTargetAngle;
    private bool _isOpen;

    public bool IsOpen => _isOpen;

    [Inject]
    public void Construct([Inject(Id = "PlayerTransform")] Transform playerTransform, SignalBus signalBus)
    {
        _playerTransform = playerTransform;
        _signalBus = signalBus;
    }

    public string GetPrompt()
    {
        return _isOpen ? "Close Door" : "Open Door";
    }

    public void Toggle()
    {
        _isOpen = !_isOpen;
        _signalBus.Fire(new PlaySoundSignal{ Sound = _isOpen ? _openSound : _closeSound, Position = transform.position });

        _currentTargetAngle = GetTargetAngle();

        if (_animationCoroutine != null)
        {
            StopCoroutine(_animationCoroutine);
        }

        _animationCoroutine = StartCoroutine(RotateDoorRoutine(_currentTargetAngle));
    }

    private float GetTargetAngle()
    {
        if (!_isOpen) return 0f;
        float direction = 1f;

        if (_autoDetectDirection)
        {
            Vector3 localPlayerPos = _pivot.InverseTransformPoint(_playerTransform.position);
            direction = localPlayerPos.x >= 0f ? -1f : 1f;
        }

        if (_invertDirection) direction *= -1f;
        return _openAngle * direction;
    }

    private IEnumerator RotateDoorRoutine(float targetAngle)
    {
        Quaternion startRotation = _pivot.localRotation;
        Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);
        float elapsed = 0f;

        while (elapsed < _openDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _openDuration;
            _pivot.localRotation = Quaternion.Slerp(startRotation, targetRotation, t);
            yield return null;
        }

        _pivot.localRotation = targetRotation;
    }
}
using UnityEngine;
using Zenject;

public class PlayerHeadBob : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _cameraRoot;

    [Header("Head Bob")]
    [SerializeField] private float _frequency = 10f;
    [SerializeField] private float _amplitude = 0.05f;
    [SerializeField] private float _resetSpeed = 8f;

    private IInputService _inputService;
    private PlayerCrouch _playerCrouch;
    private float _timer;
    private float _currentOffset;

    [Inject]
    public void Construct(IInputService inputService, PlayerCrouch playerCrouch)
    {
        _inputService = inputService;
        _playerCrouch = playerCrouch;
    }

    private void LateUpdate()
    {
        if (!_inputService.IsGameplayInputEnabled) return;
        ApplyBob();
    }

    private void ApplyBob()
    {
        float baseY = _playerCrouch.CurrentCameraBaseY;
        CalculateOffset();

        Vector3 localPosition = _cameraRoot.localPosition;
        localPosition.y = baseY + _currentOffset;
        _cameraRoot.localPosition = localPosition;
    }

    private void CalculateOffset()
    {
        if (_inputService.MoveInput == Vector2.zero)
        {
            _timer = 0f;
            //_currentOffset = Mathf.Lerp(_currentOffset, 0f, _resetSpeed * Time.deltaTime);
            float blend = 1f - Mathf.Exp(-_resetSpeed * Time.deltaTime);
            _currentOffset = Mathf.Lerp(_currentOffset, 0f, blend);
            return;
        }

        _timer += Time.deltaTime * _frequency;
        _currentOffset = Mathf.Sin(_timer) * _amplitude;
    }
}
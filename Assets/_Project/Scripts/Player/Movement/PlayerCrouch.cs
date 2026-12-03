using UnityEngine;
using Zenject;

[RequireComponent(typeof(CharacterController))]
public class PlayerCrouch : MonoBehaviour
{
    //[Header("References")]
    //[SerializeField] private Transform _cameraRoot;

    [Header("Crouch")]
    [SerializeField] private float _standHeight = 1.8f;
    [SerializeField] private float _crouchHeight = 1.0f;
    [SerializeField] private float _lerpSpeed = 8f;

    [Header("Camera")]
    [SerializeField] private float _standCameraY = 1.6f;
    [SerializeField] private float _crouchCameraY = 0.7f;

    [Header("Ceiling Check")]
    [SerializeField] private LayerMask _ceilingMask;

    private CharacterController _characterController;
    private IInputService _inputService;

    private bool _isCrouched;
    private float _toleranceShrink = 0.98f;
    private float _targetHeight;
    private float _targetCameraY;
    private float _currentCameraBaseY;
    public float CurrentCameraBaseY => _currentCameraBaseY;

    [Inject]
    public void Construct(IInputService inputService)
    {
        _inputService = inputService;
    }

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _targetHeight = _standHeight;
        _targetCameraY = _standCameraY;
        _currentCameraBaseY = _standCameraY;
    }

    private void Update()
    {
        if (!_inputService.IsGameplayInputEnabled) return;
        HandleInput();
        SmoothCrouch();
    }

    private void HandleInput()
    {
        if (!_inputService.IsCrouchPressed) return;

        if (_isCrouched)
        {
            if (!CanStandUp()) return;
        }

        _isCrouched = !_isCrouched;
        _targetHeight = _isCrouched ? _crouchHeight : _standHeight;
        _targetCameraY = _isCrouched ? _crouchCameraY : _standCameraY;
    }

    private void SmoothCrouch()
    {
        SmoothCollider();
        SmoothCamera();
    }

    private void SmoothCollider()
    {
        float previousHeight = _characterController.height;
        float newHeight = Mathf.Lerp(_characterController.height, _targetHeight, _lerpSpeed * Time.deltaTime);
        _characterController.height = newHeight;
        AdjustCenter(previousHeight, newHeight);
    }

    private void AdjustCenter(float oldHeight, float newHeight)
    {
        float delta = newHeight - oldHeight;
        Vector3 center = _characterController.center;
        center.y += delta * 0.5f;
        _characterController.center = center;
    }

    private void SmoothCamera()
    {
        float blend = 1f - Mathf.Exp(-_lerpSpeed * Time.deltaTime);
        _currentCameraBaseY = Mathf.Lerp(_currentCameraBaseY, _targetCameraY, blend);

        /*Vector3 localPosition = _cameraRoot.localPosition;
        localPosition.y = Mathf.Lerp(localPosition.y, _targetCameraY, _lerpSpeed * Time.deltaTime);
        _currentCameraBaseY = localPosition.y;
        _cameraRoot.localPosition = localPosition;*/
    }
    private bool CanStandUp()
    {
        Vector3 center = transform.position + _characterController.center;
        float radius = _characterController.radius * _toleranceShrink;
        float halfHeight = _standHeight * 0.5f;
        Vector3 top = center + Vector3.up * (halfHeight - radius);
        Vector3 bottom = center - Vector3.up * (halfHeight - radius);

        return !Physics.CheckCapsule(bottom, top, radius, _ceilingMask, QueryTriggerInteraction.Ignore);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (_characterController == null) return;

        Gizmos.color = Color.red;
        Vector3 center = transform.position + _characterController.center;
        float radius = _characterController.radius * _toleranceShrink;
        float halfHeight = _standHeight * 0.5f;
        Vector3 top = center + Vector3.up * (halfHeight - radius);
        Vector3 bottom = center - Vector3.up * (halfHeight - radius);

        Gizmos.DrawWireSphere(top, radius);
        Gizmos.DrawWireSphere(bottom, radius);
    }
#endif
}
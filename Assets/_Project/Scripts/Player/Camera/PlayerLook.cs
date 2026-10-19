using UnityEngine;
using Zenject;

public class PlayerLook : MonoBehaviour
{
    [Header("Look")]
    [SerializeField] private Transform _cameraRoot;
    [SerializeField] private float _sensitivity = 0.15f;

    private IInputService _inputService;
    private float _xRotation;

    [Inject]
    public void Construct(IInputService inputService)
    {
        _inputService = inputService;
    }

    private void Update()
    {
        if (!_inputService.IsGameplayInputEnabled) return;
        Rotate();
    }

    private void Rotate()
    {
        Vector2 look = _inputService.LookInput * _sensitivity;

        _xRotation -= look.y;
        _xRotation = Mathf.Clamp(_xRotation, -80f, 80f);
        _cameraRoot.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * look.x);
    }
}
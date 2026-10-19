using UnityEngine;
using Zenject;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _walkSpeed = 4f;
    [SerializeField] private float _runSpeed = 7f;

    private CharacterController _characterController;
    private IInputService _inputService;

    [Inject]
    public void Construct(IInputService inputService)
    {
        _inputService = inputService;
    }

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (!_inputService.IsGameplayInputEnabled) return;
        Move();
    }

    private void Move()
    {
        Vector2 input = _inputService.MoveInput;
        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        float speed = _inputService.IsSprintPressed ? _runSpeed : _walkSpeed;
        _characterController.Move(direction * speed * Time.deltaTime);
    }
}
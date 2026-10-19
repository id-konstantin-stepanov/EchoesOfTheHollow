using UnityEngine;
using Zenject;

public class PlayerJump : MonoBehaviour
{
    [Header("Jump")]
    [SerializeField] private float _jumpHeight = 2f;

    private IInputService _inputService;
    private PlayerGravity _playerGravity;
    private PlayerGroundChecker _groundChecker;

    [Inject]
    public void Construct(IInputService inputService, PlayerGravity playerGravity, PlayerGroundChecker groundChecker)
    {
        _inputService = inputService;
        _playerGravity = playerGravity;
        _groundChecker = groundChecker;
    }

    private void Update()
    {
        if (!_inputService.IsGameplayInputEnabled) return;
        TryJump();
    }

    private void TryJump()
    {
        if (!_groundChecker.IsGrounded) return;
        if (!_inputService.IsJumpPressed) return;

        float jumpVelocity = Mathf.Sqrt(_jumpHeight * -2f * _playerGravity.Gravity);
        _playerGravity.SetVelocity(jumpVelocity);
    }
}
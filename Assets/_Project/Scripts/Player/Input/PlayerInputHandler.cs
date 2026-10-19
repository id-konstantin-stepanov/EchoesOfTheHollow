using UnityEngine;

public class PlayerInputHandler : IInputService
{
    private PlayerInputActions _actions;
    public Vector2 MoveInput => _actions.Player.Move.ReadValue<Vector2>();
    public Vector2 LookInput => _actions.Player.Look.ReadValue<Vector2>();
    public bool IsSprintPressed => _actions.Player.Sprint.IsPressed();
    public bool IsJumpPressed => _actions.Player.Jump.WasPressedThisFrame();
    public bool IsCrouchPressed => _actions.Player.Crouch.WasPressedThisFrame();
    public bool IsInteractPressed => _actions.Player.Interact.WasPressedThisFrame();
    public bool IsInventoryPressed => _actions.Player.Inventory.WasPressedThisFrame();
    public bool IsJournalPressed => _actions.Player.Journal.WasPressedThisFrame();
    public bool IsFlashlightPressed => _actions.Player.Flashlight.WasPressedThisFrame();
    public bool IsReloadBatteryPressed => _actions.Player.ReloadBattery.WasPressedThisFrame();

    private bool _isGameplayEnabled = true;
    public bool IsGameplayInputEnabled => _isGameplayEnabled;

    public void EnableGameplayInput()
    {
        _isGameplayEnabled = true;
    }

    public void DisableGameplayInput()
    {
        _isGameplayEnabled = false;
    }

    public PlayerInputHandler()
    {
        _actions = new PlayerInputActions();
        _actions.Enable();
    }
}
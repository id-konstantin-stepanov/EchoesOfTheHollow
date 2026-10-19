using UnityEngine;

public interface IInputService
{
    Vector2 MoveInput { get; }
    Vector2 LookInput { get; }

    bool IsSprintPressed { get; }
    bool IsJumpPressed { get; }
    bool IsCrouchPressed { get; }
    bool IsInteractPressed { get; }
    bool IsInventoryPressed { get; }
    bool IsJournalPressed { get; }
    bool IsGameplayInputEnabled { get; }
    bool IsFlashlightPressed { get; }
    bool IsReloadBatteryPressed { get; }
    void EnableGameplayInput();
    void DisableGameplayInput();
}
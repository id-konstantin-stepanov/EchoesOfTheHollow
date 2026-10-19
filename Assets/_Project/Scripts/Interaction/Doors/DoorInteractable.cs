using UnityEngine;

public class DoorInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Door _door;

    public string GetPrompt()
    {
        return "Open Door";
    }

    public void Interact()
    {
        _door.Toggle();
    }
}
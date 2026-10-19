using UnityEngine;
using Zenject;

public class PickupItem : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData _itemData;
    [SerializeField] private MonologueLine _pickupLine;

    private IInventoryService _inventory;
    private SignalBus _signalBus;

    [Inject]
    public void Construct(IInventoryService inventory, SignalBus signalBus)
    {
        _inventory = inventory;
        _signalBus = signalBus;
    }

    public string GetPrompt()
    {
        return "Pick Up";
    }

    public void Interact()
    {
        bool success = _inventory.Add(_itemData);
        if (success)
        {
            _signalBus.Fire(new MonologueSignal { Line = _pickupLine });
            _signalBus.Fire(new PlaySoundSignal { Sound = _itemData.PickupSound, Position = transform.position });
            Destroy(gameObject);
        }
    }
}
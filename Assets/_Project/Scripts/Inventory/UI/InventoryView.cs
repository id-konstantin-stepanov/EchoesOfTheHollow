using UnityEngine;
using Zenject;

public class InventoryView : MonoBehaviour
{
    [SerializeField] private Transform _slotsRoot;

    private InventorySlotView[] _slots;
    private IInventoryService _inventory;
    private SignalBus _signalBus;

    [Inject]
    public void Construct(IInventoryService inventory, SignalBus signalBus)
    {
        _inventory = inventory;
        _signalBus = signalBus;
    }

    private void Awake()
    {
        _slots = _slotsRoot.GetComponentsInChildren<InventorySlotView>(true);
    }

    private void OnEnable()
    {
        _signalBus.Subscribe<InventoryChangedSignal>(Refresh);
    }

    private void OnDisable()
    {
        _signalBus.Unsubscribe<InventoryChangedSignal>(Refresh);
    }

    private void Refresh()
    {
        var data = _inventory.GetSlots();

        for (int i = 0; i < _slots.Length; i++)
        {
            if (i < data.Count)
            {
                _slots[i].Render(data[i]);
            }
            else
            {
                _slots[i].Clear();
            }
        }
    }
}
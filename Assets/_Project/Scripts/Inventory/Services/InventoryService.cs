using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class InventoryService : IInventoryService
{
    private readonly SignalBus _signalBus;
    private readonly List<InventorySlot> _slots = new();
    private const int MaxSlots = 16;

    public InventoryService(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    public bool Add(ItemData item, int amount = 1)
    {
        while (amount > 0)
        {
            if (item.isStackable)
            {
                // Ищем слот с тем же предметом (id), который еще не полный
                InventorySlot existingSlot = _slots.Find(x => x.Item.id == item.id && x.Amount < item.maxStack);

                if (existingSlot != null)
                {
                    int freeSpace = item.maxStack - existingSlot.Amount;
                    int amountToAdd = Mathf.Min(freeSpace, amount);
                    existingSlot.Amount += amountToAdd;
                    amount -= amountToAdd;
                    continue;
                }
            }

            if (_slots.Count >= MaxSlots)
            {
                Notify();
                return false;
            }

            int newAmount = item.isStackable ? Mathf.Min(amount, item.maxStack) : 1;
            _slots.Add( new InventorySlot(item, newAmount));
            amount -= newAmount;
        }

        Notify();
        return true;
    }

    public bool Remove(string itemId, int amount = 1)
    {
        InventorySlot slot = _slots.Find(x => x.Item.id == itemId);
        if (slot == null) return false;

        slot.Amount -= amount;
        if (slot.Amount <= 0)
        {
            _slots.Remove(slot);
        }

        Notify();
        return true;
    }

    public bool Contains(string itemId)
    {
        return _slots.Exists(x => x.Item.id == itemId);
    }

    public IReadOnlyList<InventorySlot> GetSlots() => _slots;

    private void Notify()
    {
        _signalBus.Fire<InventoryChangedSignal>();
    }
}
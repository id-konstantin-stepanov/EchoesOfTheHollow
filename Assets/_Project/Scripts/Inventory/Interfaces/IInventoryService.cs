using System.Collections.Generic;

public interface IInventoryService
{
    bool Add(ItemData item, int amount = 1);
    bool Remove(string itemId, int amount = 1);
    bool Contains(string itemId);

    IReadOnlyList<InventorySlot> GetSlots();
}
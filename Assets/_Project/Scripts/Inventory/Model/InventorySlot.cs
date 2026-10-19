[System.Serializable]
public class InventorySlot
{
    public ItemData Item;
    public int Amount;

    public InventorySlot(ItemData item, int amount)
    {
        Item = item;
        Amount = amount;
    }
}
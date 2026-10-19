public class PuzzleContext
{
    public IInventoryService Inventory { get; }
    public PowerService Power { get; }

    public PuzzleContext(IInventoryService inventory, PowerService power)
    {
        Inventory = inventory;
        Power = power;
    }
}
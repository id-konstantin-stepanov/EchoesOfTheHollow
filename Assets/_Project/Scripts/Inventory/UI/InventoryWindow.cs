public class InventoryWindow : ToggleableWindow
{
    protected override bool IsTogglePressed()
    {
        return _inputService.IsInventoryPressed;
    }
}
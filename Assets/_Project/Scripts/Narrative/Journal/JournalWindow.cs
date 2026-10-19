public class JournalWindow : ToggleableWindow
{
    protected override bool IsTogglePressed()
    {
        return _inputService.IsJournalPressed;
    }
}
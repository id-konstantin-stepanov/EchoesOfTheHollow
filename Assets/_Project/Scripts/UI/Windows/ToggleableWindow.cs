public abstract class ToggleableWindow : BaseWindow
{
    protected abstract bool IsTogglePressed();

    private void Update()
    {
        if (!IsTogglePressed()) return;

        if (IsCurrent(this))
        {
            Hide();
            return;
        }

        if (IsAnyWindowOpened()) return;
        Show();
    }
}
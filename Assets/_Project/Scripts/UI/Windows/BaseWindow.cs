using UnityEngine;
using Zenject;

[RequireComponent(typeof(CanvasGroup))]
public abstract class BaseWindow : MonoBehaviour
{
    private static BaseWindow _currentWindow;
    protected IInputService _inputService;
    private CanvasGroup _canvasGroup;

    [Inject]
    public void Construct(IInputService inputService)
    {
        _inputService = inputService;
    }

    protected virtual void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        HideInstant();
    }

    public virtual void Show()
    {
        if (IsVisible()) return;

        _currentWindow = this;
        _inputService.DisableGameplayInput();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SetCanvasState(true);
    }

    public virtual void Hide()
    {
        if (!IsVisible()) return;

        if (_currentWindow == this)
        {
            _currentWindow = null;
        }

        _inputService.EnableGameplayInput();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SetCanvasState(false);
    }

    public bool IsVisible()
    {
        return _canvasGroup.alpha > 0.5f;
    }

    public static bool IsAnyWindowOpened()
    {
        return _currentWindow != null;
    }

    public static bool IsCurrent(BaseWindow window)
    {
        return _currentWindow == window;
    }

    protected void SetCanvasState(bool visible)
    {
        _canvasGroup.alpha = visible ? 1f : 0f;
        _canvasGroup.blocksRaycasts = visible;
        _canvasGroup.interactable = visible;
    }

    private void HideInstant()
    {
        SetCanvasState(false);
    }

    private void OnDestroy()
    {
        if (_currentWindow == this)
        {
            _currentWindow = null;
        }
    }
}
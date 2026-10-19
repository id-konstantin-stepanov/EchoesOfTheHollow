using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Zenject;

public class InventorySlotView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _amount;

    private ItemTooltip _tooltip;
    private InventorySlot _slot;

    [Inject]
    public void Construct(ItemTooltip tooltip)
    {
        _tooltip = tooltip;
    }

    public void Render(InventorySlot slot)
    {
        _slot = slot;
        _icon.sprite = slot.Item.icon;
        _icon.enabled = true;
        _amount.text = slot.Amount > 1 ? slot.Amount.ToString() : "";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_slot == null) return;

        _tooltip.Show(_slot.Item);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _tooltip.Hide();
    }

    public void Clear()
    {
        _icon.sprite = null;
        _icon.enabled = false;
        _amount.text = "";
    }
}
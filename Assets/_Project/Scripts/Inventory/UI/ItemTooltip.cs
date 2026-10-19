using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class ItemTooltip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;

    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        Hide();
    }

    private void Update()
    {
        if (_canvasGroup.alpha > 0)
        {
            transform.position = Input.mousePosition + new Vector3(20f, -20f);
        }
    }

    public void Show(ItemData item)
    {
        _nameText.text = item.itemName;
        _descriptionText.text = item.description;
        _canvasGroup.alpha = 1f;
    }

    public void Hide()
    {
        _canvasGroup.alpha = 0f;
    }
}
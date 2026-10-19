using TMPro;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class MonologueView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _text;

    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        Hide();
    }

    public void Show(string message)
    {
        _text.text = message;

        _canvasGroup.alpha = 1f;
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        _text.text = string.Empty;

        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }
}
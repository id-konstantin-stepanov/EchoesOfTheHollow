using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _prompt;

    public void Show(string text)
    {
        _prompt.text = text;
        _prompt.enabled = true;
    }

    public void Hide()
    {
        _prompt.enabled = false;
    }
}
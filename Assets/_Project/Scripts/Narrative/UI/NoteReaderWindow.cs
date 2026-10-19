using TMPro;
using UnityEngine;

public class NoteReaderWindow : BaseWindow
{
    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private TextMeshProUGUI _content;

    public void Show(NoteData note)
    {
        _title.text = note.title;
        _content.text = note.content;
        Show();
    }
}
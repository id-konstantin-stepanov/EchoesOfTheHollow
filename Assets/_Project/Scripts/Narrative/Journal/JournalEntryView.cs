using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class JournalEntryView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _title;
    [SerializeField] private Image _icon;

    private NoteData _noteData;
    private JournalView _journalView;
    private SignalBus _signalBus;

    public void Initialize(NoteData note, JournalView journalView, SignalBus signalBus)
    {
        _noteData = note;
        _journalView = journalView;
        _signalBus = signalBus;

        _title.text = note.title;
        _icon.sprite = note.preview;
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        _signalBus.Fire(new PlaySoundSignal { Sound = _noteData.NoteJournalFlipSound, Position = transform.position });
        _journalView.ShowNote(_noteData);
    }
}
using UnityEngine;
using TMPro;
using Zenject;

public class JournalView : MonoBehaviour
{
    [Header("List")]
    [SerializeField] private JournalEntryView _entryPrefab;
    [SerializeField] private Transform _contentRoot;

    [Header("Reader")]
    [SerializeField] private TextMeshProUGUI _noteTitle;
    [SerializeField] private TextMeshProUGUI _noteBody;

    private IJournalService _journal;
    private SignalBus _signalBus;

    [Inject]
    public void Construct(IJournalService journal, SignalBus signalBus)
    {
        _journal = journal;
        _signalBus = signalBus;
    }

    private void OnEnable()
    {
        _signalBus.Subscribe<NoteCollectedSignal>(Refresh);
        Refresh();
    }

    private void OnDisable()
    {
        _signalBus.Unsubscribe<NoteCollectedSignal>(Refresh);
    }

    public void Refresh()
    {
        foreach (Transform child in _contentRoot)
        {
            Destroy(child.gameObject);
        }

        foreach (NoteData note in _journal.GetAll())
        {
            JournalEntryView entry = Instantiate(_entryPrefab, _contentRoot);
            entry.Initialize(note, this, _signalBus);
        }
    }

    public void ShowNote(NoteData note)
    {
        _noteTitle.text = note.title;
        _noteBody.text = note.content;
    }
}
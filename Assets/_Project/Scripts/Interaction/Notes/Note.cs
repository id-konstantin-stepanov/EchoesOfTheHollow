using UnityEngine;
using Zenject;

public class Note : MonoBehaviour, IInteractable
{
    [SerializeField] private NoteData _noteData;

    private IJournalService _journal;
    private NoteReaderWindow _reader;
    private SignalBus _signalBus;

    [Inject]
    public void Construct(IJournalService journal, NoteReaderWindow reader, SignalBus signalBus)
    {
        _journal = journal;
        _reader = reader;
        _signalBus = signalBus;
    }

    public string GetPrompt()
    {
        return "Read Note";
    }

    public void Interact()
    {
        _signalBus.Fire(new PlaySoundSignal { Sound = _noteData.NotePickupSound, Position = transform.position });
        _journal.Add(_noteData);
        _reader.Show(_noteData);
        gameObject.SetActive(false);
    }
}
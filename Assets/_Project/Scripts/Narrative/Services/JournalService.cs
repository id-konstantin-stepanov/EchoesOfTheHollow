using System.Collections.Generic;
using Zenject;

public class JournalService : IJournalService
{
    private readonly SignalBus _signalBus;
    private readonly List<NoteData> _notes = new();

    public JournalService(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    public void Add(NoteData note)
    {
        if (Contains(note.id)) return;
        
        _notes.Add(note);
        _signalBus.Fire( new NoteCollectedSignal{ Note = note });
    }

    public bool Contains(string noteId)
    {
        return _notes.Exists(x => x.id == noteId);
    }

    public IReadOnlyList<NoteData> GetAll() => _notes;
}
using System.Collections.Generic;

public interface IJournalService
{
    public void Add(NoteData note);
    public bool Contains(string noteId);
    public IReadOnlyList<NoteData> GetAll();
}
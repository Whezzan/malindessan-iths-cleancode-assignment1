using CrmApp;

namespace CrmApp.Tests;

public class FakeNoteRepository : INoteRepository
{
    public List<Note> Notes { get; } = new();

    public List<Note> GetAll() => Notes;

    public void Add(Note note)
    {
        note.Id = Notes.Count == 0 ? 1 : Notes.Max(n => n.Id) + 1;
        Notes.Add(note);
    }

    public void Remove(int id) => Notes.RemoveAll(n => n.Id == id);
}

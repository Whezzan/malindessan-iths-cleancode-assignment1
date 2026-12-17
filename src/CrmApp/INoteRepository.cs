namespace CrmApp;

public interface INoteRepository
{
    List<Note> GetAll();
    void Add(Note note);
    void Remove(int id);
}

public class InMemoryNoteRepository : INoteRepository
{
    public List<Note> GetAll() => Store.Notes;

    public void Add(Note note)
    {
        note.Id = Store.Notes.Count == 0 ? 1 : Store.Notes.Max(n => n.Id) + 1;
        Store.Notes.Add(note);
    }

    public void Remove(int id)
    {
        Store.Notes.RemoveAll(n => n.Id == id);
    }
}

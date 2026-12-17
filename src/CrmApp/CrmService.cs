namespace CrmApp;

public interface ICrmService
{
    List<Note> GetNotes();
    void AddNote(Note n);
    void DeleteNote(int id);
}

public class CrmService : ICrmService
{
    public List<Note> GetNotes() => Store.Notes;

    public void AddNote(Note n)
    {
        n.Id = Store.Notes.Count + 1;
        Store.Notes.Add(n);
    }

    public void DeleteNote(int id)
    {
        Store.Notes.RemoveAll(n => n.Id == id);
    }
}

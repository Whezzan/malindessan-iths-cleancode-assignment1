namespace CrmApp;

public interface INoteService
{
    List<Note> GetNotes();
    void AddNote(Note note);
    void DeleteNote(int id);
    bool IsOverdue(Note note);
}

public class NoteService : INoteService
{
    private readonly INoteRepository _repository;
    private readonly TimeProvider _timeProvider;

    public NoteService(INoteRepository repository, TimeProvider timeProvider)
    {
        _repository = repository;
        _timeProvider = timeProvider;
    }

    public List<Note> GetNotes() => _repository.GetAll();

    public void AddNote(Note note) => _repository.Add(note);

    public void DeleteNote(int id) => _repository.Remove(id);

    public bool IsOverdue(Note note) =>
        NoteDueStatus.IsOverdue(note, _timeProvider.GetLocalNow().DateTime);
}

using CrmApp;

namespace CrmApp.Tests;

public class NoteServiceTests
{
    private readonly FakeNoteRepository _repository = new();
    private readonly NoteService _service;

    public NoteServiceTests()
    {
        var now = new DateTimeOffset(2025, 12, 15, 10, 0, 0, TimeSpan.Zero);
        _service = new NoteService(_repository, new FixedTimeProvider(now));
    }

    [Fact]
    public void AddNote_stores_note_in_repository()
    {
        var note = new Note { CustomerId = 1, Text = "Ring" };

        _service.AddNote(note);

        Assert.Contains(note, _repository.Notes);
    }

    [Fact]
    public void GetNotes_returns_notes_from_repository()
    {
        _repository.Notes.Add(new Note { Id = 1, Text = "Första" });

        var notes = _service.GetNotes();

        Assert.Single(notes);
    }

    [Fact]
    public void DeleteNote_removes_note_from_repository()
    {
        _repository.Notes.Add(new Note { Id = 1, Text = "Första" });

        _service.DeleteNote(1);

        Assert.Empty(_repository.Notes);
    }

    [Fact]
    public void IsOverdue_uses_time_from_time_provider()
    {
        var yesterday = new Note { Due = new DateTime(2025, 12, 14) };
        var tomorrow = new Note { Due = new DateTime(2025, 12, 16) };

        Assert.True(_service.IsOverdue(yesterday));
        Assert.False(_service.IsOverdue(tomorrow));
    }

    private class FakeNoteRepository : INoteRepository
    {
        public List<Note> Notes { get; } = new();

        public List<Note> GetAll() => Notes;

        public void Add(Note note) => Notes.Add(note);

        public void Remove(int id) => Notes.RemoveAll(n => n.Id == id);
    }

    private class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;

        public FixedTimeProvider(DateTimeOffset now) => _now = now;

        public override DateTimeOffset GetUtcNow() => _now;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}

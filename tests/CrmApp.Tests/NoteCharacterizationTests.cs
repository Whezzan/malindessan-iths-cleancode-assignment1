using CrmApp;

namespace CrmApp.Tests;

[Collection("Store")]
public class NoteCharacterizationTests
{
    private readonly CrmService _svc = new();

    public NoteCharacterizationTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test" },
        };
        Store.Notes = new List<Note>
        {
            new Note { Id = 1, CustomerId = 1, Text = "Första", Due = new DateTime(2025, 12, 1) },
            new Note { Id = 2, CustomerId = 1, Text = "Andra", Due = new DateTime(2025, 12, 2) },
        };
    }

    [Fact]
    public void AddNote_adds_note_to_list()
    {
        _svc.AddNote(new Note { CustomerId = 1, Text = "Ny" });

        Assert.Equal(3, _svc.GetNotes().Count);
    }

    [Fact]
    public void AddNote_on_empty_list_gives_id_1()
    {
        Store.Notes = new List<Note>();
        var note = new Note { CustomerId = 1, Text = "Ny" };

        _svc.AddNote(note);

        Assert.Equal(1, note.Id);
    }

    [Fact]
    public void AddNote_gives_id_count_plus_one()
    {
        var note = new Note { CustomerId = 1, Text = "Ny" };

        _svc.AddNote(note);

        Assert.Equal(3, note.Id);
    }

    [Fact]
    public void DeleteNote_removes_note_with_given_id()
    {
        _svc.DeleteNote(1);

        var notes = _svc.GetNotes();
        Assert.Single(notes);
        Assert.DoesNotContain(notes, n => n.Id == 1);
    }

    [Fact]
    public void DeleteNote_with_unknown_id_does_nothing()
    {
        var exception = Record.Exception(() => _svc.DeleteNote(99));

        Assert.Null(exception);
        Assert.Equal(2, _svc.GetNotes().Count);
    }

    [Fact]
    public void AddNote_after_delete_reuses_existing_id_today()
    {
        _svc.DeleteNote(1);
        var note = new Note { CustomerId = 1, Text = "Ny" };

        _svc.AddNote(note);

        Assert.Equal(2, note.Id);
        Assert.Equal(2, _svc.GetNotes().Count(n => n.Id == 2));
    }
}

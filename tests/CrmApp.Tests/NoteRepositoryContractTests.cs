using CrmApp;

namespace CrmApp.Tests;

public abstract class NoteRepositoryContractTests
{
    protected abstract INoteRepository CreateRepository();

    [Fact]
    public void Add_makes_note_visible_in_GetAll()
    {
        var repository = CreateRepository();
        var note = new Note { CustomerId = 1, Text = "Ring" };

        repository.Add(note);

        Assert.Contains(note, repository.GetAll());
    }

    [Fact]
    public void Add_gives_note_an_id()
    {
        var repository = CreateRepository();
        var note = new Note { CustomerId = 1, Text = "Ring" };

        repository.Add(note);

        Assert.True(note.Id > 0);
    }

    [Fact]
    public void Added_notes_get_different_ids()
    {
        var repository = CreateRepository();
        var first = new Note { CustomerId = 1, Text = "Första" };
        var second = new Note { CustomerId = 1, Text = "Andra" };

        repository.Add(first);
        repository.Add(second);

        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Add_after_remove_gives_unique_id()
    {
        var repository = CreateRepository();
        var first = new Note { CustomerId = 1, Text = "Första" };
        var second = new Note { CustomerId = 1, Text = "Andra" };
        repository.Add(first);
        repository.Add(second);
        repository.Remove(first.Id);

        var third = new Note { CustomerId = 1, Text = "Tredje" };
        repository.Add(third);

        Assert.NotEqual(second.Id, third.Id);
    }

    [Fact]
    public void Remove_deletes_note_with_given_id()
    {
        var repository = CreateRepository();
        var note = new Note { CustomerId = 1, Text = "Ring" };
        repository.Add(note);

        repository.Remove(note.Id);

        Assert.DoesNotContain(note, repository.GetAll());
    }

    [Fact]
    public void Remove_with_missing_id_does_nothing()
    {
        var repository = CreateRepository();
        repository.Add(new Note { CustomerId = 1, Text = "Ring" });

        var exception = Record.Exception(() => repository.Remove(999));

        Assert.Null(exception);
        Assert.Single(repository.GetAll());
    }
}

[Collection("Store")]
public class InMemoryNoteRepositoryContractTests : NoteRepositoryContractTests
{
    protected override INoteRepository CreateRepository()
    {
        Store.Notes = new List<Note>();
        return new InMemoryNoteRepository();
    }
}

public class FakeNoteRepositoryContractTests : NoteRepositoryContractTests
{
    protected override INoteRepository CreateRepository() => new FakeNoteRepository();
}

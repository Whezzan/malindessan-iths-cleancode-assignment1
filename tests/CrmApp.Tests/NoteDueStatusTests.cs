using CrmApp;

namespace CrmApp.Tests;

public class NoteDueStatusTests
{
    private static readonly DateTime Now = new(2025, 12, 15, 10, 0, 0);

    [Fact]
    public void Note_due_yesterday_and_not_done_is_overdue()
    {
        var note = new Note { Due = new DateTime(2025, 12, 14) };

        Assert.True(NoteDueStatus.IsOverdue(note, Now));
    }

    [Fact]
    public void Note_due_tomorrow_is_not_overdue()
    {
        var note = new Note { Due = new DateTime(2025, 12, 16) };

        Assert.False(NoteDueStatus.IsOverdue(note, Now));
    }

    [Fact]
    public void Done_note_is_never_overdue()
    {
        var note = new Note { Due = new DateTime(2025, 12, 14), Done = true };

        Assert.False(NoteDueStatus.IsOverdue(note, Now));
    }

    [Fact]
    public void Note_due_today_is_overdue_already_today()
    {
        var note = new Note { Due = new DateTime(2025, 12, 15) };

        Assert.True(NoteDueStatus.IsOverdue(note, Now));
    }
}

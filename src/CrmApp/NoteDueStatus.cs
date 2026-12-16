namespace CrmApp;

public static class NoteDueStatus
{
    public static bool IsOverdue(Note note, DateTime now)
    {
        return note.Due < now && !note.Done;
    }
}

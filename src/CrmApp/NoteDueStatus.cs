namespace CrmApp;

public static class NoteDueStatus
{
    public static bool IsOverdue(Note note, DateTime now)
    {
        return note.Due.Date < now.Date && !note.Done;
    }
}

namespace CrmApp;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        var parts = email.Split('@');

        return parts.Length == 2 && parts.All(part => !string.IsNullOrWhiteSpace(part));
    }
}

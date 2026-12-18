namespace CrmApp;

public static class Helpers
{
    public static bool IsValidEmail(string email)
    {
        var parts = email.Split('@');

        return parts.Length == 2 && parts.All(part => !string.IsNullOrWhiteSpace(part));
    }

    public static string Money(double v)
    {
        return v + " kr";
    }

    // public static string Money2(double v) { return v.ToString("N2") + " SEK"; }

    public static string Fmt(Customer x)
    {
        string r = x.Name + " (" + x.Company + ")";
        if (x.Type == "VIP") r = "** " + r;
        if (x.Type == "Premium") r = "* " + r;
        return r;
    }
}

namespace CrmApp;

public static class CustomerDisplayName
{
    public const string Unknown = "Okänd kund";

    public static string For(Customer? customer)
    {
        return customer?.Name ?? Unknown;
    }
}

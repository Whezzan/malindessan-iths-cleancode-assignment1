using CrmApp;

namespace CrmApp.Tests;

public class CustomerDisplayNameTests
{
    [Fact]
    public void Existing_customer_shows_its_name()
    {
        var customer = new Customer { Name = "Anna" };

        Assert.Equal("Anna", CustomerDisplayName.For(customer));
    }

    [Fact]
    public void Missing_customer_shows_unknown_customer()
    {
        Assert.Equal("Okänd kund", CustomerDisplayName.For(null));
    }
}

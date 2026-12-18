using CrmApp;

namespace CrmApp.Tests;

public class HelpersTests
{
    [Fact]
    public void Normal_email_is_valid()
    {
        Assert.True(Helpers.IsValidEmail("anna@example.test"));
    }

    [Fact]
    public void Email_without_domain_is_invalid()
    {
        Assert.False(Helpers.IsValidEmail("anna@"));
    }
}

[Collection("Store")]
public class CrmServiceTests
{
    private readonly CustomerService _svc = new(new InMemoryCustomerRepository());

    public CrmServiceTests()
    {
        Store.Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
            new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
        };
        Store.Notes = new List<Note>();
    }

    [Fact]
    public void Search_finds_customer_by_company()
    {
        var result = _svc.Search("testbolaget");

        Assert.Single(result);
    }

    [Fact]
    public void Search_finds_customer_by_name_in_any_case()
    {
        var result = _svc.Search("anna");

        Assert.Single(result);
    }

    [Fact]
    public void Add_gives_every_customer_a_unique_id()
    {
        _svc.Delete(1);
        _svc.Add(new Customer { Name = "Erik", Email = "erik@example.test" });
        _svc.Add(new Customer { Name = "Frida", Email = "frida@example.test" });

        var ids = _svc.GetAll().Select(c => c.Id).ToList();

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void Total_value_is_the_sum_of_all_deals()
    {
        var total = _svc.GetTotalValue();

        Assert.Equal(2230.3, total);
    }
}

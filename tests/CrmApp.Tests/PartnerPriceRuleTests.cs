using CrmApp;

namespace CrmApp.Tests;

public class PartnerPriceRuleTests
{
    private readonly PartnerPriceRule _rule = new();

    [Fact]
    public void Applies_to_partner_customer()
    {
        Assert.True(_rule.AppliesTo(new Customer { Type = "Partner" }));
    }

    [Fact]
    public void Does_not_apply_to_standard_customer()
    {
        Assert.False(_rule.AppliesTo(new Customer { Type = "Standard" }));
    }

    [Fact]
    public void Partner_gets_twenty_percent_off_before_vat()
    {
        Assert.Equal(100, _rule.Calculate(100), 10);
    }
}

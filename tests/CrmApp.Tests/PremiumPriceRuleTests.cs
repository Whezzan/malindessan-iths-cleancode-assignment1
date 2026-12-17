using CrmApp;

namespace CrmApp.Tests;

public class PremiumPriceRuleTests
{
    private readonly PremiumPriceRule _rule = new();

    [Fact]
    public void Applies_to_premium_customer()
    {
        Assert.True(_rule.AppliesTo(new Customer { Type = "Premium" }));
    }

    [Fact]
    public void Does_not_apply_to_standard_customer()
    {
        Assert.False(_rule.AppliesTo(new Customer { Type = "Standard" }));
    }

    [Fact]
    public void Premium_gets_ten_percent_off_before_vat()
    {
        Assert.Equal(112.5, _rule.Calculate(100), 10);
    }
}

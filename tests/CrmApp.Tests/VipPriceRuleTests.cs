using CrmApp;

namespace CrmApp.Tests;

public class VipPriceRuleTests
{
    private readonly VipPriceRule _rule = new();

    [Fact]
    public void Applies_to_vip_customer()
    {
        Assert.True(_rule.AppliesTo(new Customer { Type = "VIP" }));
    }

    [Fact]
    public void Does_not_apply_to_standard_customer()
    {
        Assert.False(_rule.AppliesTo(new Customer { Type = "Standard" }));
    }

    [Fact]
    public void Vip_pays_105_for_a_price_of_100()
    {
        Assert.Equal(105, _rule.Calculate(100), 10);
    }
}

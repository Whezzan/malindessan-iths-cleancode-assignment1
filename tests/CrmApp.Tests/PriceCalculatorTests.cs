using CrmApp;

namespace CrmApp.Tests;

public class PriceCalculatorTests
{
    private readonly PriceCalculator _calculator = new(new IPriceRule[]
    {
        new PremiumPriceRule(),
        new VipPriceRule(),
    });

    [Fact]
    public void Uses_premium_rule_for_premium_customer()
    {
        var result = _calculator.Calculate(new Customer { Type = "Premium" }, 100);

        Assert.Equal(112.5, result, 10);
    }

    [Fact]
    public void Uses_vip_rule_for_vip_customer()
    {
        var result = _calculator.Calculate(new Customer { Type = "VIP" }, 100);

        Assert.Equal(105, result, 10);
    }

    [Fact]
    public void Customer_without_matching_rule_pays_price_plus_vat()
    {
        var result = _calculator.Calculate(new Customer { Type = "Okänd" }, 100);

        Assert.Equal(125, result, 10);
    }

    [Fact]
    public void Calculator_without_rules_gives_price_plus_vat()
    {
        var calculator = new PriceCalculator(Array.Empty<IPriceRule>());

        var result = calculator.Calculate(new Customer { Type = "Premium" }, 100);

        Assert.Equal(125, result, 10);
    }
}

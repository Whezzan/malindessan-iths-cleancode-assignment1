using CrmApp;
using Microsoft.Extensions.DependencyInjection;

namespace CrmApp.Tests;

public class PricingCharacterizationTests
{
    private readonly PriceCalculator _calculator = new ServiceCollection()
        .AddPricing()
        .BuildServiceProvider()
        .GetRequiredService<PriceCalculator>();

    [Theory]
    [InlineData("Standard", 100, 125)]
    [InlineData("Premium", 100, 112.5)]
    [InlineData("VIP", 100, 105)]
    [InlineData("Partner", 100, 100)]
    [InlineData("Education", 100, 106.25)]
    [InlineData("Okänd", 100, 125)]
    [InlineData("Standard", 0, 0)]
    public void Calc_gives_todays_price_for_customer_type(string type, double price, double expected)
    {
        var customer = new Customer { Type = type };

        var result = _calculator.Calculate(customer, price);

        Assert.Equal(expected, result, 10);
    }

    [Fact]
    public void Premium_customer_object_gets_premium_price()
    {
        var customer = new PremiumCustomer { Type = "Premium" };

        var result = _calculator.Calculate(customer, 100);

        Assert.Equal(112.5, result, 10);
    }
}

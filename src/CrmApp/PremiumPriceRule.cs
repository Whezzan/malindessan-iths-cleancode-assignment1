namespace CrmApp;

public class PremiumPriceRule : IPriceRule
{
    private const double DiscountRate = 0.1;
    private const double VatMultiplier = 1.25;

    public bool AppliesTo(Customer customer)
    {
        return customer.Type == "Premium";
    }

    public double Calculate(double price)
    {
        var discountedPrice = price - price * DiscountRate;

        return discountedPrice * VatMultiplier;
    }
}

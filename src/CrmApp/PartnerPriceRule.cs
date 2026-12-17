namespace CrmApp;

public class PartnerPriceRule : IPriceRule
{
    private const double DiscountRate = 0.2;
    private const double VatMultiplier = 1.25;

    public bool AppliesTo(Customer customer)
    {
        return customer.Type == "Partner";
    }

    public double Calculate(double price)
    {
        var discountedPrice = price - price * DiscountRate;

        return discountedPrice * VatMultiplier;
    }
}

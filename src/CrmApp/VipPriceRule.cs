namespace CrmApp;

public class VipPriceRule : IPriceRule
{
    private const double VatMultiplier = 1.25;
    private const double DiscountOnBasePriceAfterVat = 0.2;

    public bool AppliesTo(Customer customer)
    {
        return customer.Type == "VIP";
    }

    public double Calculate(double price)
    {
        var priceWithVat = price * VatMultiplier;

        return priceWithVat - price * DiscountOnBasePriceAfterVat;
    }
}

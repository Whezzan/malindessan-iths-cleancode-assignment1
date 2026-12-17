namespace CrmApp;

public class VipPriceRule : IPriceRule
{
    private const double DiscountOnBasePriceAfterVat = 0.2;

    public bool AppliesTo(Customer customer)
    {
        return customer.Type == "VIP";
    }

    public double Calculate(double price)
    {
        var priceWithVat = price * Vat.Multiplier;

        return priceWithVat - price * DiscountOnBasePriceAfterVat;
    }
}

namespace CrmApp;

public class PremiumPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer)
    {
        return customer.Type == "Premium";
    }

    public double Calculate(double price)
    {
        return (price - price * 0.1) * 1.25;
    }
}

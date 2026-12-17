namespace CrmApp;

public class PremiumPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer)
    {
        return false;
    }

    public double Calculate(double price)
    {
        return 0;
    }
}

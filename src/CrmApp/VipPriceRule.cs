namespace CrmApp;

public class VipPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer)
    {
        return customer.Type == "VIP";
    }

    public double Calculate(double price)
    {
        return price * 1.25 - price * 0.2;
    }
}

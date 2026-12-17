namespace CrmApp;

public class PartnerPriceRule : IPriceRule
{
    public bool AppliesTo(Customer customer)
    {
        return customer.Type == "Partner";
    }

    public double Calculate(double price)
    {
        return (price - price * 0.2) * 1.25;
    }
}

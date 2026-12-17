namespace CrmApp;

public class PriceCalculator
{
    private readonly IEnumerable<IPriceRule> _rules;

    public PriceCalculator(IEnumerable<IPriceRule> rules)
    {
        _rules = rules;
    }

    public double Calculate(Customer customer, double price)
    {
        return 0;
    }
}

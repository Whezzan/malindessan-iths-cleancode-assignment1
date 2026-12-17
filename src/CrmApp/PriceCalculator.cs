namespace CrmApp;

public class PriceCalculator
{
    private const double VatMultiplier = 1.25;

    private readonly IEnumerable<IPriceRule> _rules;

    public PriceCalculator(IEnumerable<IPriceRule> rules)
    {
        _rules = rules;
    }

    public double Calculate(Customer customer, double price)
    {
        var rule = _rules.FirstOrDefault(r => r.AppliesTo(customer));
        if (rule == null)
            return price * VatMultiplier;
        return rule.Calculate(price);
    }
}

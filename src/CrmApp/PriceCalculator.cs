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
        var rule = _rules.FirstOrDefault(r => r.AppliesTo(customer));
        if (rule == null)
            return price * Vat.Multiplier;
        return rule.Calculate(price);
    }
}

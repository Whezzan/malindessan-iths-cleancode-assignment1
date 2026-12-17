namespace CrmApp
{
    public class StandardPriceRule : IPriceRule
    {

        public bool AppliesTo(Customer customer)
        {
            return customer.Type == "Standard";
        }

        public double Calculate(double price)
        {
            return price * Vat.Multiplier;
        }
    }
}

namespace CrmApp
{
    public class StandardPriceRule
    {
        private const double VatMultiplier = 1.25;

        public bool AppliesTo(Customer customer)
        {
            return customer.Type == "Standard";
        }

        public double Calculate(double price)
        {
            return price * VatMultiplier;
        }
    }
}

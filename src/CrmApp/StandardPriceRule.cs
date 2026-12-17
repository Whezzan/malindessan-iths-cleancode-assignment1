namespace CrmApp
{
    public class StandardPriceRule
    {
        public bool AppliesTo(Customer customer)
        {
            return customer.Type == "Standard";
        }

        public double Calculate(double price)
        {
            return price * 1.25;
        }
    }
}

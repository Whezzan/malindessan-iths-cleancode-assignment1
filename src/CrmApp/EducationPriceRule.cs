namespace CrmApp
{
    public class EducationPriceRule
    {
        public bool AppliesTo(Customer customer)
        {
            return customer.Type == "Education";
        }

        public double Calculate(double price)
        {
            return (price - price * 0.15) * 1.25;
        }
    }
}

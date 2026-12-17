namespace CrmApp
{
    public class EducationPriceRule : IPriceRule
    {
        private const double DiscountRate = 0.15;

        public bool AppliesTo(Customer customer)
        {
            return customer.Type == "Education";
        }

        public double Calculate(double price)
        {
            var discountedPrice = price - price * DiscountRate;

            return discountedPrice * Vat.Multiplier;
        }
    }
}

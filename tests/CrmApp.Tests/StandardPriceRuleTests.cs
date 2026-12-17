namespace CrmApp.Tests
{
    public class StandardPriceRuleTests
    {
        private readonly StandardPriceRule _sut = new();

        [Fact]
        public void Calculate_adds_25_percent_vat()
        {
            var priceWithVat = _sut.Calculate(100);

            Assert.Equal(125, priceWithVat);
        }

        [Fact]
        public void AppliesTo_standard_customer_returns_true()
        {
            var customer = new Customer { Type = "Standard" };

            Assert.True(_sut.AppliesTo(customer));
        }

        [Fact]
        public void AppliesTo_premium_customer_returns_false()
        {
            var customer = new PremiumCustomer { Type = "Premium" };

            Assert.False(_sut.AppliesTo(customer));
        }
    }
}

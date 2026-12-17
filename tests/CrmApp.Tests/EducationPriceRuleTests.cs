namespace CrmApp.Tests
{
    public class EducationPriceRuleTests
    {
        private readonly EducationPriceRule _sut = new();

        [Fact]
        public void Calculate_gives_15_percent_discount_before_vat()
        {
            var priceWithVat = _sut.Calculate(100);

            Assert.Equal(106.25, priceWithVat, 10);
        }

        [Fact]
        public void AppliesTo_education_customer_returns_true()
        {
            var customer = new Customer { Type = "Education" };

            Assert.True(_sut.AppliesTo(customer));
        }

        [Fact]
        public void AppliesTo_standard_customer_returns_false()
        {
            var customer = new Customer { Type = "Standard" };

            Assert.False(_sut.AppliesTo(customer));
        }
    }
}

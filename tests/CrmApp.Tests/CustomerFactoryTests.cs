namespace CrmApp.Tests
{
    public class CustomerFactoryTests
    {
        [Fact]
        public void Create_with_type_Premium_gives_PremiumCustomer()
        {
            var customer = CustomerFactory.Create("Premium", "Bo Testsson", "bo@test.test", "Testbolaget", 100);

            Assert.IsType<PremiumCustomer>(customer);
        }

        [Theory]
        [InlineData("Standard")]
        [InlineData("VIP")]
        [InlineData("Education")]
        public void Create_with_other_type_gives_regular_Customer(string type)
        {
            var customer = CustomerFactory.Create(type, "Anna Exempel", "anna@test.test", "Exempel AB", 100);

            Assert.IsType<Customer>(customer);
        }

        [Fact]
        public void Create_puts_each_form_value_in_the_right_property()
        {
            var customer = CustomerFactory.Create("Standard", "Torkel Test", "torkel@test.test", "Testbolaget", 1250.5);

            Assert.Equal("Standard", customer.Type);
            Assert.Equal("Torkel Test", customer.Name);
            Assert.Equal("torkel@test.test", customer.Email);
            Assert.Equal("Testbolaget", customer.Company);
            Assert.Equal(1250.5, customer.DealValue);
        }

        [Fact]
        public void Create_gives_new_customer_status_Lead()
        {
            var customer = CustomerFactory.Create("Standard", "Torkel Test", "torkel@test.test", "Testbolaget", 100);

            Assert.Equal("Lead", customer.Status);
        }
    }
}

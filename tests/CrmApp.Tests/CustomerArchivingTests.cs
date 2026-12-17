namespace CrmApp.Tests
{
    [Collection("Store")]
    public class CustomerArchivingTests
    {
        private readonly CustomerService _sut = new(new InMemoryCustomerRepository());

        [Fact]
        public void Archive_premium_customer_keeps_its_status()
        {
            var premiumCustomer = new PremiumCustomer { Id = 2, Name = "Bo Testsson", Type = "Premium", Status = "Active" };
            Store.Customers = new List<Customer> { premiumCustomer };

            _sut.Archive(2);

            Assert.Equal("Active", premiumCustomer.Status);
        }
    }
}

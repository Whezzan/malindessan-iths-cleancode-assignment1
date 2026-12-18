namespace CrmApp.Tests
{
    public class CustomerArchivingTests
    {
        private readonly FakeCustomerRepository _repository = new();
        private readonly CustomerService _sut;

        public CustomerArchivingTests()
        {
            _sut = new CustomerService(_repository);
        }

        [Fact]
        public void Archive_premium_customer_keeps_its_status()
        {
            var premiumCustomer = new PremiumCustomer { Id = 2, Name = "Bo Testsson", Type = "Premium", Status = "Active" };
            _repository.Customers = new List<Customer> { premiumCustomer };

            _sut.Archive(2);

            Assert.Equal("Active", premiumCustomer.Status);
        }

        [Fact]
        public void Archive_regular_customer_returns_true()
        {
            var regularCustomer = new Customer { Id = 1, Name = "Anna Exempel", Status = "Active" };
            _repository.Customers = new List<Customer> { regularCustomer };

            var wasArchived = _sut.Archive(1);

            Assert.True(wasArchived);
        }

        [Fact]
        public void Archive_premium_customer_returns_false()
        {
            var premiumCustomer = new PremiumCustomer { Id = 2, Name = "Bo Testsson", Type = "Premium", Status = "Active" };
            _repository.Customers = new List<Customer> { premiumCustomer };

            var wasArchived = _sut.Archive(2);

            Assert.False(wasArchived);
        }

        [Fact]
        public void Premium_customers_in_start_data_cannot_be_archived()
        {
            var premiumCustomers = Store.CreateCustomers().Where(customer => customer.Type == "Premium");

            Assert.All(premiumCustomers, customer => Assert.False(customer.Archive()));
        }
    }
}

namespace CrmApp.Tests
{
    [Collection("Store")]
    public class CustomerRepositoryTests
    {
        private readonly InMemoryCustomerRepository _sut = new();
        private readonly Customer _anna = new Customer { Id = 1, Name = "Anna Exempel" };
        private readonly Customer _bo = new Customer { Id = 2, Name = "Bo Testsson" };

        public CustomerRepositoryTests()
        {
            Store.Customers = new List<Customer> { _anna, _bo };
        }

        [Fact]
        public void GetAll_returns_all_customers()
        {
            var allCustomers = _sut.GetAll();

            Assert.Equal(new List<Customer> { _anna, _bo }, allCustomers);
        }

        [Fact]
        public void GetById_returns_customer_with_matching_id()
        {
            var customer = _sut.GetById(2);

            Assert.Equal(_bo, customer);
        }

        [Fact]
        public void Add_saves_customer_and_gives_it_an_id()
        {
            var newCustomer = new Customer { Name = "Torkel Test" };

            _sut.Add(newCustomer);

            Assert.Contains(newCustomer, Store.Customers);
            Assert.Equal(3, newCustomer.Id);
        }

        [Fact]
        public void Remove_removes_only_customer_with_matching_id()
        {
            _sut.Remove(1);

            var remainingCustomer = Assert.Single(Store.Customers);
            Assert.Equal(_bo, remainingCustomer);
        }

        [Fact]
        public void Add_after_remove_gives_id_that_is_not_in_use()
        {
            var newCustomer = new Customer { Name = "Torkel Test" };

            _sut.Remove(_anna.Id);
            _sut.Add(newCustomer);

            Assert.NotEqual(_bo.Id, newCustomer.Id);
        }
    }
}

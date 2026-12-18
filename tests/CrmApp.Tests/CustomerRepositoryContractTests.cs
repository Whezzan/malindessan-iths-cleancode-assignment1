namespace CrmApp.Tests
{
    public abstract class CustomerRepositoryContractTests
    {
        private readonly Customer _anna = new Customer { Name = "Anna Exempel" };
        private readonly Customer _bo = new Customer { Name = "Bo Testsson" };

        protected abstract ICustomerRepository CreateRepository();

        private ICustomerRepository CreateRepositoryWithAnnaAndBo()
        {
            var repository = CreateRepository();
            repository.Add(_anna);
            repository.Add(_bo);
            return repository;
        }

        [Fact]
        public void GetAll_returns_all_customers()
        {
            var repository = CreateRepositoryWithAnnaAndBo();

            Assert.Equal(new List<Customer> { _anna, _bo }, repository.GetAll());
        }

        [Fact]
        public void GetById_returns_customer_with_matching_id()
        {
            var repository = CreateRepositoryWithAnnaAndBo();

            Assert.Equal(_bo, repository.GetById(_bo.Id));
        }

        [Fact]
        public void Add_gives_customer_the_next_id()
        {
            var repository = CreateRepositoryWithAnnaAndBo();
            var newCustomer = new Customer { Name = "Torkel Test" };

            repository.Add(newCustomer);

            Assert.Equal(3, newCustomer.Id);
        }

        [Fact]
        public void Remove_removes_only_customer_with_matching_id()
        {
            var repository = CreateRepositoryWithAnnaAndBo();

            repository.Remove(_anna.Id);

            Assert.Equal(_bo, Assert.Single(repository.GetAll()));
        }

        [Fact]
        public void Add_after_remove_gives_id_that_is_not_in_use()
        {
            var repository = CreateRepositoryWithAnnaAndBo();
            var newCustomer = new Customer { Name = "Torkel Test" };

            repository.Remove(_anna.Id);
            repository.Add(newCustomer);

            Assert.NotEqual(_bo.Id, newCustomer.Id);
        }
    }

    [Collection("Store")]
    public class InMemoryCustomerRepositoryContractTests : CustomerRepositoryContractTests
    {
        protected override ICustomerRepository CreateRepository()
        {
            Store.Customers = new List<Customer>();
            return new InMemoryCustomerRepository();
        }
    }

    public class FakeCustomerRepositoryContractTests : CustomerRepositoryContractTests
    {
        protected override ICustomerRepository CreateRepository() => new FakeCustomerRepository();
    }
}


namespace CrmApp.Tests
{
    [Collection("Store")]
    public class CustomerCharacterizationTests
    {
        private readonly CrmService _sut = new();

        public CustomerCharacterizationTests()
        {
            Store.Customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Anna Exempel", Email = "anna@example.test", Company = "Exempel AB", DealValue = 1250.10 },
                new PremiumCustomer { Id = 2, Name = "Bo Testsson", Email = "bo@example.test", Company = "Testbolaget", Type = "Premium", DealValue = 980.20 },
            };
        }

        [Fact]
        public void Search_finds_Bo_by_company_name()
        {
            var result = _sut.Search("testbolaget");

            var customer = Assert.Single(result);

            Assert.Equal("Bo Testsson", customer.Name);
        }

        [Fact]
        public void Can_get_customer_after_adding()
        {
            var newCustomer = new Customer { Name = "Torkel Test", Email = "torkel@test.test", Company = "TestCompany" };

            _sut.Add(newCustomer);

            var savedCustomer = _sut.GetById(newCustomer.Id);

            Assert.NotNull(savedCustomer);
            Assert.Equal("torkel@test.test", savedCustomer.Email);
        }

        [Fact]
        public void Customer_status_shows_archived()
        {
            const int customerId = 1;

            _sut.Archive(customerId);

            var archivedCustomer = _sut.GetById(customerId);

            Assert.NotNull(archivedCustomer);
            Assert.Equal("Arkiverad", archivedCustomer.Status);
        }

    }
}

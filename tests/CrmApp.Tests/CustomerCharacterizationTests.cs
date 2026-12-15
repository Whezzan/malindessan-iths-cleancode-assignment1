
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

        [Theory]
        [InlineData("Testbolaget")]
        [InlineData("testbolaget")]
        [InlineData("TESTBOLAGET")]
        [InlineData("bolag")]
        public void Search_by_company_ignores_case_and_matches_part_of_name(string searchText)
        {
            var result = _sut.Search(searchText);

            var customer = Assert.Single(result);
            Assert.Equal("Testbolaget", customer.Company);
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

        [Fact]
        public void Double_email_gives_error_and_no_new_customer()
        {
            var newCustomer = new Customer { Name = "Anna-Test Test", Email = "anna@example.test" };

            var error = Assert.Throws<InvalidOperationException>(() => _sut.Add(newCustomer));

            Assert.Equal("E-post finns redan", error.Message);
            Assert.Equal(2, _sut.GetAll().Count);
        }

        [Theory]
        [InlineData("", "torkel@test.test")]
        [InlineData("Torkel Test", "")]
        public void Add_currently_accepts_empty_name_or_email(string name, string email)
        {
            var newCustomer = new Customer { Name = name, Email = email };

            _sut.Add(newCustomer);

            Assert.Equal(3, _sut.GetAll().Count);
        }

        [Fact]
        public void Get_customer_by_unknown_id_returns_null()
        {
           var customer = _sut.GetById(999);

            Assert.Null(customer);
        }

        [Fact]
        public void Delete_removes_correct_customer()
        {
            _sut.Delete(1);

            Assert.Null(_sut.GetById(1));
            Assert.NotNull(_sut.GetById(2));
        }

        [Fact]
        public void Delete_customer_with_unknown_id_deletes_no_customer()
        {
            _sut.Delete(999);

            Assert.Equal(2, _sut.GetAll().Count);
        }

        [Fact]
        public void Archive_with_unknown_id_archives_no_customer()
        {
            _sut.Archive(999);

            Assert.DoesNotContain(_sut.GetAll(), customer => customer.Status == "Arkiverad");
        }

        [Fact]
        public void Archive_currently_archives_regular_customer_with_type_premium()
        {
            var johanna = new Customer
            {
                Id = 11,
                Name = "Johanna Tänkt",
                Email = "johanna@example.test",
                Type = "Premium",
                Status = "Lead"
            };
            Store.Customers.Add(johanna);

            _sut.Archive(11);

            Assert.Equal("Arkiverad", johanna.Status);
        }

        [Theory]
        [InlineData("Anna Exempel")]
        [InlineData("Anna")]
        public void Search_by_name_matches_full_name_or_part_of_name(string searchText)
        {
            var result = _sut.Search(searchText);

            var customer = Assert.Single(result);
            Assert.Equal("Anna Exempel", customer.Name);
        }

        [Fact]
        public void Search_without_match_returns_empty_list()
        {
            var foundCustomers = _sut.Search("finns inte");

            Assert.Empty(foundCustomers);
        }

        [Fact]
        public void Search_with_empty_text_returns_all_customers()
        {
            var foundCustomers = _sut.Search("");

            Assert.Equal(2, foundCustomers.Count);
        }
    }
}

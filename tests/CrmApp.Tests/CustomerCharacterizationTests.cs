
namespace CrmApp.Tests
{
    [Collection("Store")]
    public class CustomerCharacterizationTests
    {
        private readonly CustomerService _sut = new(new InMemoryCustomerRepository());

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

        [Fact]
        public void Stats_shows_count_and_average_deal_value_per_status()
        {
            var activeCustomerWithDeal100 = new Customer { Status = "Active", DealValue = 100 };
            var activeCustomerWithDeal300 = new Customer { Status = "Active", DealValue = 300 };
            var leadCustomerWithDeal50 = new Customer { Status = "Lead", DealValue = 50 };
            var lostCustomerWithDeal10 = new Customer { Status = "Lost", DealValue = 10 };

            Store.Customers = new List<Customer>
            {
                activeCustomerWithDeal100,
                activeCustomerWithDeal300,
                leadCustomerWithDeal50,
                lostCustomerWithDeal10
            };

            var statsText = _sut.Stats();

            var twoActiveWithAverage200 = "Active: 2 st, snitt 200\n";
            var oneLeadWithAverage50 = "Lead: 1 st, snitt 50\n";
            var oneLostWithAverage10 = "Lost: 1 st, snitt 10\n";

            Assert.Equal(twoActiveWithAverage200 + oneLeadWithAverage50 + oneLostWithAverage10, statsText);
        }

        [Fact]
        public void Stats_without_customers_returns_empty_text()
        {
            Store.Customers = new List<Customer>();

            var statsText = _sut.Stats();

            Assert.Equal("", statsText);
        }

        [Fact]
        public void Archiving_a_premium_customer_is_not_supported()
        {
            const int premiumCustomerId = 2;

            Assert.Throws<NotSupportedException>(() => _sut.Archive(premiumCustomerId));
        }

        [Fact]
        public void Total_value_is_the_sum_of_all_deals()
        {
            const double sumOfAnnasAndBosDeals = 2230.3;

            var totalValue = _sut.GetTotalValue();

            Assert.Equal(sumOfAnnasAndBosDeals, totalValue);
        }

        [Fact]
        public void Normal_email_is_valid()
        {
            Assert.True(Helpers.IsValidEmail("anna@example.test"));
        }

        [Fact]
        public void Email_with_only_at_sign_is_accepted()
        {
            Assert.True(Helpers.IsValidEmail("@"));
        }
    }
}


namespace CrmApp.Tests
{
    public class CustomerServiceTests
    {
        private readonly FakeCustomerRepository _repository = new();
        private readonly CustomerService _sut;

        public CustomerServiceTests()
        {
            _sut = new CustomerService(_repository);
        }

        [Fact]
        public void Add_saves_new_customer()
        {
            var newCustomer = new Customer { Name = "Torkel Test", Email = "torkel@test.test" };

            _sut.Add(newCustomer);

            var savedCustomer = Assert.Single(_repository.Customers);
            Assert.Equal("torkel@test.test", savedCustomer.Email);
        }

        [Theory]
        [InlineData("", "torkel@test.test", "Namn saknas")]
        [InlineData(" ", "torkel@test.test", "Namn saknas")]
        [InlineData("Torkel Test", "", "E-post saknas")]
        [InlineData("Torkel Test", " ", "E-post saknas")]
        public void Add_without_name_or_email_gives_error_and_saves_no_customer(string name, string email, string expectedMessage)
        {
            var newCustomer = new Customer { Name = name, Email = email };

            var error = Assert.Throws<InvalidOperationException>(() => _sut.Add(newCustomer));

            Assert.Equal(expectedMessage, error.Message);
            Assert.Empty(_repository.Customers);
        }

        [Theory]
        [InlineData("torkel.test")]
        [InlineData("torkel@")]
        [InlineData("@test.test")]
        [InlineData("@")]
        public void Add_with_invalid_email_gives_error_and_saves_no_customer(string invalidEmail)
        {
            var newCustomer = new Customer { Name = "Torkel Test", Email = invalidEmail };

            var error = Assert.Throws<InvalidOperationException>(() => _sut.Add(newCustomer));

            Assert.Equal("Ogiltig e-post", error.Message);
            Assert.Empty(_repository.Customers);
        }

        [Fact]
        public void GetById_returns_customer_with_matching_id()
        {
            _repository.Customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Anna Exempel" },
                new Customer { Id = 2, Name = "Bo Testsson" }
            };

            var customer = _sut.GetById(2);

            Assert.NotNull(customer);
            Assert.Equal("Bo Testsson", customer.Name);
        }

        [Fact]
        public void Delete_removes_only_customer_with_matching_id()
        {
            _repository.Customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Anna Exempel" },
                new Customer { Id = 2, Name = "Bo Testsson" }
            };

            _sut.Delete(1);

            var remainingCustomer = Assert.Single(_repository.Customers);
            Assert.Equal("Bo Testsson", remainingCustomer.Name);
        }

        [Fact]
        public void Archive_sets_customer_status_to_archived()
        {
            var customer = new Customer { Id = 1, Name = "Anna Exempel", Status = "Active" };
            _repository.Customers = new List<Customer> { customer };

            _sut.Archive(1);

            Assert.Equal("Arkiverad", customer.Status);
        }

        [Theory]
        [InlineData("Bo Testsson")]
        [InlineData("Testbolaget")]
        public void Search_finds_customer_by_name_or_company(string searchText)
        {
            _repository.Customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Anna Exempel", Company = "Exempel AB" },
                new Customer { Id = 2, Name = "Bo Testsson", Company = "Testbolaget" }
            };

            var foundCustomers = _sut.Search(searchText);

            var customer = Assert.Single(foundCustomers);
            Assert.Equal("Bo Testsson", customer.Name);
        }

        [Theory]
        [InlineData("åsa demo")]
        [InlineData("ÅSA DEMO")]
        public void Search_by_name_ignores_case(string searchText)
        {
            _repository.Customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Anna Exempel" },
                new Customer { Id = 2, Name = "Åsa Demo" }
            };

            var foundCustomers = _sut.Search(searchText);

            var customer = Assert.Single(foundCustomers);
            Assert.Equal("Åsa Demo", customer.Name);
        }

        [Fact]
        public void GetAll_returns_all_customers()
        {
            var anna = new Customer { Id = 1, Name = "Anna Exempel" };
            var bo = new Customer { Id = 2, Name = "Bo Testsson" };
            _repository.Customers = new List<Customer> { anna, bo };

            var allCustomers = _sut.GetAll();

            Assert.Equal(new List<Customer> { anna, bo }, allCustomers);
        }

        [Fact]
        public void GetTotalValue_returns_sum_of_all_deal_values()
        {
            _repository.Customers = new List<Customer>
            {
                new Customer { Id = 1, DealValue = 100 },
                new Customer { Id = 2, DealValue = 250 }
            };

            var totalValue = _sut.GetTotalValue();

            Assert.Equal(350, totalValue);
        }

        [Fact]
        public void Stats_returns_count_and_average_deal_value_for_status()
        {
            _repository.Customers = new List<Customer>
            {
                new Customer { Id = 1, Status = "Active", DealValue = 100 },
                new Customer { Id = 2, Status = "Active", DealValue = 300 }
            };

            var statsText = _sut.Stats();

            Assert.Equal("Active: 2 st, snitt 200\n", statsText);
        }


        [Fact]
        public void Stats_does_not_write_to_console()
        {
            _repository.Customers = new List<Customer>
            {
                new Customer { Id = 1, Status = "Active", DealValue = 100 }
            };
            var originalConsole = Console.Out;
            var capturedConsole = new StringWriter();

            try
            {
                Console.SetOut(capturedConsole);
                _sut.Stats();
            }
            finally
            {
                Console.SetOut(originalConsole);
            }

            Assert.Empty(capturedConsole.ToString());
        }
    }
}

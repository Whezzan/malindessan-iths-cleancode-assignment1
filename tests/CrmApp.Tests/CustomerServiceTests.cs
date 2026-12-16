using System;
using System.Collections.Generic;
using System.Text;

namespace CrmApp.Tests
{
    [Collection("Store")]
    public class CustomerServiceTests
    {
        private readonly CustomerService _sut = new();

        public CustomerServiceTests()
        {
            Store.Customers = new List<Customer>();
        }

        [Fact]
        public void Add_saves_new_customer()
        {
            var newCustomer = new Customer { Name = "Torkel Test", Email = "torkel@test.test" };

            _sut.Add(newCustomer);

            var savedCustomer = Assert.Single(Store.Customers);
            Assert.Equal("torkel@test.test", savedCustomer.Email);
        }
    }
}

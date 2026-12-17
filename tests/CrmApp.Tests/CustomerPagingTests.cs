namespace CrmApp.Tests
{
    public class CustomerPagingTests
    {
        private readonly List<Customer> _elevenCustomers = Enumerable.Range(1, 11)
            .Select(id => new Customer { Id = id })
            .ToList();

        [Fact]
        public void First_page_shows_customer_number_10()
        {
            var firstPage = CustomerPaging.GetPage(_elevenCustomers, 0);

            Assert.Contains(firstPage, customer => customer.Id == 10);
        }
    }
}

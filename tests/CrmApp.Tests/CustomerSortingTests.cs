namespace CrmApp.Tests
{
    public class CustomerSortingTests
    {
        private readonly Customer _anna = new Customer { Name = "Anna Exempel", Company = "Zeta AB", DealValue = 100 };
        private readonly Customer _bo = new Customer { Name = "Bo Testsson", Company = "Alfa AB", DealValue = 300 };
        private readonly Customer _cecilia = new Customer { Name = "Cecilia Påhitt", Company = "Beta AB", DealValue = 200 };

        private List<Customer> UnsortedCustomers => new() { _cecilia, _anna, _bo };

        [Fact]
        public void Sort_by_name_orders_customers_by_name()
        {
            var sortedCustomers = CustomerSorting.Sort(UnsortedCustomers, "name");

            Assert.Equal(new List<Customer> { _anna, _bo, _cecilia }, sortedCustomers);
        }

        [Fact]
        public void Sort_by_company_orders_customers_by_company()
        {
            var sortedCustomers = CustomerSorting.Sort(UnsortedCustomers, "company");

            Assert.Equal(new List<Customer> { _bo, _cecilia, _anna }, sortedCustomers);
        }

        [Fact]
        public void Sort_by_value_orders_highest_deal_value_first()
        {
            var sortedCustomers = CustomerSorting.Sort(UnsortedCustomers, "value");

            Assert.Equal(new List<Customer> { _bo, _cecilia, _anna }, sortedCustomers);
        }

        [Fact]
        public void Sort_with_unknown_choice_keeps_the_order()
        {
            var sortedCustomers = CustomerSorting.Sort(UnsortedCustomers, "okänd");

            Assert.Equal(new List<Customer> { _cecilia, _anna, _bo }, sortedCustomers);
        }
    }
}

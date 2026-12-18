namespace CrmApp.Tests
{
    public class FakeCustomerRepository : ICustomerRepository
    {
        public List<Customer> Customers { get; } = new();
        public List<Customer> GetAll() => Customers;
        public Customer? GetById(int id) => Customers.FirstOrDefault(c => c.Id == id);
        public void Add(Customer customer) => Customers.Add(customer);
        public void Remove(int id) => Customers.RemoveAll(c => c.Id == id);
    }
}

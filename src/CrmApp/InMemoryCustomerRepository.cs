namespace CrmApp
{
    public class InMemoryCustomerRepository : ICustomerRepository
    {
        public List<Customer> GetAll()
        {
            return Store.Customers;
        }

        public Customer? GetById(int id)
        {
            return Store.Customers.FirstOrDefault(c => c.Id == id);
        }

        public void Add(Customer customer)
        {
            customer.Id = Store.Customers.Count == 0 ? 1 : Store.Customers.Max(c => c.Id) + 1;
            Store.Customers.Add(customer);
        }

        public void Remove(int id)
        {
            Store.Customers.RemoveAll(c => c.Id == id);
        }
    }
}

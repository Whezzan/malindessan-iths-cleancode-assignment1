namespace CrmApp
{
    public class InMemoryCustomerRepository : ICustomerRepository
    {
        public List<Customer> GetAll()
        {
            return new List<Customer>();
        }

        public Customer? GetById(int id)
        {
            return null;
        }

        public void Add(Customer customer)
        {
        }

        public void Remove(int id)
        {
        }
    }
}

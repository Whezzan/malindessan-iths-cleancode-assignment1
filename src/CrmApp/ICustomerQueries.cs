
namespace CrmApp
{
    public interface ICustomerQueries
    {
        List<Customer> GetAll();
        Customer? GetById(int id);
    }
}

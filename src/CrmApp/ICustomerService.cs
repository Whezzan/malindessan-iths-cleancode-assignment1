namespace CrmApp
{
    public interface ICustomerService : ICustomerQueries
    {
        void Add(Customer customer);
        void Delete(int id);
        bool Archive(int id);
        List<Customer> Search(string searchText);
        double GetTotalValue();
        string Stats();
        void SendWelcomeMail(Customer customer);
    }
}

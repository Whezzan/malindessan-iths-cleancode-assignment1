namespace CrmApp
{
    public class CustomerService : ICustomerQueries
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public List<Customer> GetAll()
        {
            return _repository.GetAll();
        }

        public void Add(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.Name))
                throw new InvalidOperationException("Namn saknas");

            if (string.IsNullOrWhiteSpace(customer.Email))
                throw new InvalidOperationException("E-post saknas");

            if (!Helpers.IsValidEmail(customer.Email))
                throw new InvalidOperationException("Ogiltig e-post");

            if (_repository.GetAll().Any(existingCustomer => existingCustomer.Email == customer.Email))
                throw new InvalidOperationException("E-post finns redan");

            _repository.Add(customer);
        }

        public Customer? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Delete(int id)
        {
            _repository.Remove(id);
        }

        public bool Archive(int id)
        {
            return GetById(id)?.Archive() ?? false;
        }

        public void SendWelcomeMail(Customer customer)
        {
            Console.WriteLine("Skickar mejl till " + customer.Email + ": Välkommen " + customer.Name);
        }

        public List<Customer> Search(string searchText)
        {
            return _repository.GetAll()
                .Where(c => c.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                    || c.Company.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public double GetTotalValue()
        {
            return _repository.GetAll().Sum(c => c.DealValue);
        }

        public string Stats()
        {
            var statsText = StatsForStatus("Active") + StatsForStatus("Lead") + StatsForStatus("Lost");
            Console.WriteLine(statsText);
            return statsText;
        }

        private string StatsForStatus(string status)
        {
            var customersWithStatus = _repository.GetAll().Where(c => c.Status == status).ToList();

            if (customersWithStatus.Count == 0)
                return "";

            var averageDealValue = customersWithStatus.Average(c => c.DealValue);

            return $"{status}: {customersWithStatus.Count} st, snitt {averageDealValue}\n";
        }
    }
}

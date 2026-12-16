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

        public void Add(Customer c)
        {
            if (_repository.GetAll().Any(x => x.Email == c.Email))
                throw new InvalidOperationException("E-post finns redan");
            _repository.Add(c);
        }

        public Customer? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Delete(int id)
        {
            _repository.Remove(id);
        }

        public void Archive(int id)
        {
            GetById(id)?.Archive();
        }

        public void SendWelcomeMail(Customer c)
        {
            Console.WriteLine("Skickar mejl till " + c.Email + ": Välkommen " + c.Name);
        }

        public List<Customer> Search(string q)
        {
            return _repository.GetAll()
                .Where(c => c.Name.Contains(q) || c.Company.ToLower().Contains(q.ToLower()))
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

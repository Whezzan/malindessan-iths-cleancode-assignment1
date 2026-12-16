namespace CrmApp
{
    public class CustomerService : ICustomerQueries
    {
        public List<Customer> GetAll()
        {
            return Store.Customers;
        }

        public void Add(Customer c)
        {
            if (Store.Customers.Any(x => x.Email == c.Email))
                throw new InvalidOperationException("E-post finns redan");
            c.Id = Store.Customers.Count + 1;
            Store.Customers.Add(c);
        }

        public Customer? GetById(int id)
        {
            return Store.Customers.FirstOrDefault(c => c.Id == id);
        }

        public void Delete(int id)
        {
            Store.Customers.RemoveAll(c => c.Id == id);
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
            return Store.Customers
                .Where(c => c.Name.Contains(q) || c.Company.ToLower().Contains(q.ToLower()))
                .ToList();
        }

        public double GetTotalValue()
        {
            return Store.Customers.Sum(c => c.DealValue);
        }

        public string Stats()
        {
            var statsText = StatsForStatus("Active") + StatsForStatus("Lead") + StatsForStatus("Lost");
            Console.WriteLine(statsText);
            return statsText;
        }

        private string StatsForStatus(string status)
        {
            var customersWithStatus = Store.Customers.Where(c => c.Status == status).ToList();

            if (customersWithStatus.Count == 0)
                return "";

            var averageDealValue = customersWithStatus.Average(c => c.DealValue);

            return $"{status}: {customersWithStatus.Count} st, snitt {averageDealValue}\n";
        }
    }
}

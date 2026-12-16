namespace CrmApp
{
    public class CustomerService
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
            int a = 0, b = 0, d = 0;
            double sa = 0, sb = 0, sd = 0;
            foreach (var x in Store.Customers)
            {
                if (x.Status == "Active") { a++; sa += x.DealValue; }
                else if (x.Status == "Lead") { b++; sb += x.DealValue; }
                else if (x.Status == "Lost") { d++; sd += x.DealValue; }
            }
            string r = "";
            if (a > 0) r += "Active: " + a + " st, snitt " + sa / a + "\n";
            if (b > 0) r += "Lead: " + b + " st, snitt " + sb / b + "\n";
            if (d > 0) r += "Lost: " + d + " st, snitt " + sd / d + "\n";
            Console.WriteLine(r);
            return r;
        }
    }
}

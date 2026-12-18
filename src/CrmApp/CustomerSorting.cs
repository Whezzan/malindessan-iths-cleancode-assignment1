namespace CrmApp
{
    public static class CustomerSorting
    {
        public static List<Customer> Sort(List<Customer> customers, string sortBy)
        {
            return sortBy switch
            {
                "name" => customers.OrderBy(c => c.Name, StringComparer.Ordinal).ToList(),
                "company" => customers.OrderBy(c => c.Company, StringComparer.Ordinal).ToList(),
                "value" => customers.OrderByDescending(c => c.DealValue).ToList(),
                _ => customers
            };
        }
    }
}

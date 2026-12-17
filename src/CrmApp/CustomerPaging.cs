namespace CrmApp
{
    public static class CustomerPaging
    {
        public static List<Customer> GetPage(List<Customer> customers, int pageIndex)
        {
            return customers.Skip(pageIndex * 10).Take(10).ToList();
        }

        public static bool HasNextPage(List<Customer> customers, int pageIndex)
        {
            return (pageIndex + 1) * 10 < customers.Count;
        }
    }
}

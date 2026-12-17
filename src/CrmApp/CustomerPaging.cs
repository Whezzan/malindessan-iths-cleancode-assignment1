namespace CrmApp
{
    public static class CustomerPaging
    {
        private const int PageSize = 10;

        public static List<Customer> GetPage(List<Customer> customers, int pageIndex)
        {
            return customers.Skip(pageIndex * PageSize).Take(PageSize).ToList();
        }

        public static bool HasNextPage(List<Customer> customers, int pageIndex)
        {
            return (pageIndex + 1) * PageSize < customers.Count;
        }
    }
}

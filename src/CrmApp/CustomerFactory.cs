namespace CrmApp
{
    public static class CustomerFactory
    {
        public static Customer Create(string type, string name, string email, string company, double dealValue)
        {
            return new Customer();
        }
    }
}

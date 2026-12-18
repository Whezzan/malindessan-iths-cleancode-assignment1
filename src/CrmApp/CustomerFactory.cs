namespace CrmApp
{
    public static class CustomerFactory
    {
        public static Customer Create(string type, string name, string email, string company, double dealValue)
        {
            var customer = type == "Premium" ? new PremiumCustomer() : new Customer();
            customer.Type = type;
            customer.Name = name;
            customer.Email = email;
            customer.Company = company;
            customer.DealValue = dealValue;
            return customer;
        }
    }
}

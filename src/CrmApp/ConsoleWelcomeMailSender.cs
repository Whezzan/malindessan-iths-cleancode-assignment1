namespace CrmApp
{
    public class ConsoleWelcomeMailSender : IWelcomeMailSender
    {
        public void Send(Customer customer)
        {
            Console.WriteLine($"Skickar mejl till {customer.Email}: Välkommen {customer.Name}");
        }
    }
}

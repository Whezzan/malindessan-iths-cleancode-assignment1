namespace CrmApp.Tests
{
    public class ConsoleWelcomeMailSenderTests
    {
        private readonly ConsoleWelcomeMailSender _sut = new();

        [Fact]
        public void Send_writes_welcome_message_to_console()
        {
            var customer = new Customer { Name = "Torkel Test", Email = "torkel@test.test" };
            var originalConsole = Console.Out;
            var capturedConsole = new StringWriter();

            try
            {
                Console.SetOut(capturedConsole);
                _sut.Send(customer);
            }
            finally
            {
                Console.SetOut(originalConsole);
            }

            Assert.Contains("Skickar mejl till torkel@test.test: Välkommen Torkel Test", capturedConsole.ToString());
        }
    }
}

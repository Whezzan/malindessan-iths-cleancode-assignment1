namespace CrmApp.Tests
{
    public class ConsoleStatsLoggerTests
    {
        private readonly ConsoleStatsLogger _sut = new();

        [Fact]
        public void Log_writes_stats_text_to_console()
        {
            var statsText = "Active: 2 st, snitt 200\n";
            var originalConsole = Console.Out;
            var capturedConsole = new StringWriter();

            try
            {
                Console.SetOut(capturedConsole);
                _sut.Log(statsText);
            }
            finally
            {
                Console.SetOut(originalConsole);
            }

            Assert.Equal(statsText + Environment.NewLine, capturedConsole.ToString());
        }
    }
}

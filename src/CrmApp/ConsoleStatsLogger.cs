namespace CrmApp
{
    public class ConsoleStatsLogger : IStatsLogger
    {
        public void Log(string statsText)
        {
            Console.WriteLine(statsText);
        }
    }
}

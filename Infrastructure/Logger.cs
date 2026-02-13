using SOLID.Contracts;

namespace SOLID.Infrastructure
{
    public class Logger : ILogger
    {
        public void Log(string message)
        {
            if (AppSettings.Instance.EnablePaymentLogging)
            {
             Console.WriteLine($"[{AppSettings.Instance.Environment}] LOG: {message}");
            }
        }
    }
}

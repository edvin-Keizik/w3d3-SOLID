namespace SOLID.Infrastructure
{
    public sealed class AppSettings
    {
        private static volatile AppSettings _instance;
        private static readonly object _lock = new object();

        public string Environment { get; set; } = "Development";
        public bool EnablePaymentLogging { get; set; } = true;

        private AppSettings() { }

        public static AppSettings Instance
        {
            get
            {
                if(_instance != null) return _instance;
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new AppSettings();
                    }
                }
                return _instance;
            }
        }
    }
}
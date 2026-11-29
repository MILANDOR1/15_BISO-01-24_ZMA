namespace LogHub.Core;

public class AppConfig
{
    // Статическая переменная для хранения единственного экземпляра
    private static AppConfig? _instance;
    private static readonly object _lock = new object();

    public string OutputFilePath { get; private set; }
    public string DefaultLevel { get; private set; }

    // Приватный конструктор, чтобы нельзя было сделать new AppConfig()
    private AppConfig(string outputFilePath, string defaultLevel)
    {
        OutputFilePath = outputFilePath;
        DefaultLevel = defaultLevel;
    }

    // Единственная точка доступа к экземпляру (Потокобезопасный Singleton)
    public static AppConfig GetInstance(string outputFilePath = "logs_output.txt", string defaultLevel = "INFO")
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new AppConfig(outputFilePath, defaultLevel);
                }
            }
        }
        return _instance;
    }
    
    // Для тестов, чтобы сбросить синглтон
    public static void Reset() => _instance = null; 
}
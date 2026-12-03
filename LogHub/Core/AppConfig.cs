namespace LogHub.Core;

public class AppConfig
{
    private static AppConfig? _instance;
    private static readonly object _lock = new object();

    public string OutputFilePath { get; private set; }
    public string DefaultLevel { get; private set; }

    private AppConfig(string outputFilePath, string defaultLevel)
    {
        OutputFilePath = outputFilePath;
        DefaultLevel = defaultLevel;
    }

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
    
    public static void Reset() => _instance = null; 
}
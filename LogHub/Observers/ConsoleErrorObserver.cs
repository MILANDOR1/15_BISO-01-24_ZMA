using LogHub.Core;
namespace LogHub.Observers;
public class ConsoleErrorObserver : ILogObserver
{
    public void OnLogReceived(LogEntry entry)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[ALERT] Обнаружена ошибка: {entry.Message}");
        Console.ResetColor();
    }
}
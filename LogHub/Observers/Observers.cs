using LogHub.Core;

namespace LogHub.Observers;

public class CountObserver : ILogObserver
{
    public int Processed { get; private set; }
    public void OnEntryProcessed(LogEntry entry) => Processed++;
}

public class CriticalAlertObserver : ILogObserver
{
    public List<string> Alerts { get; } = new();
    public void OnEntryProcessed(LogEntry entry)
    {
        if (LogLevel.IsCritical(entry.Level)) Alerts.Add(entry.Message);
    }
}

public class ConsoleObserver : ILogObserver
{
    public void OnEntryProcessed(LogEntry entry) =>
        Console.WriteLine($"[PIPELINE] {entry.Timestamp:O} {entry.Level} {entry.Message}");
}

public class PullCountObserver : IPullObserver
{
    private readonly PipelineNotifier _notifier;
    public int Processed { get; private set; }
    public PullCountObserver(PipelineNotifier notifier) => _notifier = notifier;
    public void OnEntryAvailable() { while (_notifier.Pull() is { } e) Processed++; }
}
using LogHub.Core;

namespace LogHub.Sinks;

public class ConsoleSink : ILogSink
{
    public void Write(LogEntry entry)
    {
        Console.WriteLine($"[LOG] {entry.Timestamp} | {entry.Level} | {entry.Message}");
    }
}
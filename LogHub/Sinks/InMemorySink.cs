using LogHub.Core;

namespace LogHub.Sinks;

public class InMemorySink : ILogSink
{
    public List<LogEntry> Entries { get; } = new();

    public void Write(LogEntry entry)
    {
        Entries.Add(entry);
    }
}
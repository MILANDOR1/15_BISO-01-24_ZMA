namespace LogHub.Core;

public interface ILogSink
{
    void Write(LogEntry entry);
}
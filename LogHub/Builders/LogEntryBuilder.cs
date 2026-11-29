using LogHub.Core;

namespace LogHub.Builders;

public class LogEntryBuilder
{
    private LogEntry _entry = new LogEntry();

    public LogEntryBuilder WithTimestamp(DateTime timestamp)
    {
        _entry.Timestamp = timestamp;
        return this;
    }

    public LogEntryBuilder WithStream(string stream)
    {
        _entry.Stream = stream;
        return this;
    }

    public LogEntryBuilder WithLevel(string level)
    {
        _entry.Level = level;
        return this;
    }

    public LogEntryBuilder WithMessage(string message)
    {
        _entry.Message = message;
        return this;
    }

    public LogEntry Build()
    {
        return _entry;
    }
}
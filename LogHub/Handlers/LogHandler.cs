using LogHub.Core;

namespace LogHub.Handlers;

public abstract class LogHandler
{
    private LogHandler? _nextHandler;

    public LogHandler SetNext(LogHandler nextHandler)
    {
        _nextHandler = nextHandler;
        return nextHandler;
    }

    public virtual void Handle(LogEntry entry)
    {
        _nextHandler?.Handle(entry);
    }
}
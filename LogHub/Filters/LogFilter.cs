using LogHub.Core;

namespace LogHub.Filters;

public abstract class LogFilter
{
    private LogFilter? _next;

    public LogFilter SetNext(LogFilter next)
    {
        _next = next;
        return next;
    }

    public virtual LogEntry? Handle(LogEntry entry)
    {
        if (_next != null)
        {
            return _next.Handle(entry);
        }
        return entry; // Если дошли до конца, возвращаем запись
    }
}
using LogHub.Core;

namespace LogHub.Handlers;

public class LevelFilter : LogHandler
{
    private readonly string _allowedLevel;

    public LevelFilter(string allowedLevel)
    {
        _allowedLevel = allowedLevel;
    }

    public override void Handle(LogEntry entry)
    {
        if (entry.Level == _allowedLevel)
        {
            base.Handle(entry);
        }
    }
}
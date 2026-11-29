using LogHub.Core;

namespace LogHub.Handlers;

public class SinkHandler : LogHandler
{
    private readonly IEnumerable<ILogSink> _sinks;

    public SinkHandler(IEnumerable<ILogSink> sinks)
    {
        _sinks = sinks;
    }

    public override void Handle(LogEntry entry)
    {
        foreach (var sink in _sinks)
        {
            sink.Write(entry);
        }
    }
}
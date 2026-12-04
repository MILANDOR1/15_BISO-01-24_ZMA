using LogHub.Parsers;
using LogHub.Sinks;

namespace LogHub.Core;

public class LogProcessor
{
    private readonly ILogParser _parser;
    private readonly IEnumerable<ILogSink> _sinks;

    public LogProcessor(ILogParser parser, IEnumerable<ILogSink> sinks)
    {
        _parser = parser;
        _sinks = sinks;
    }

    public int Process(IEnumerable<string> rawLogs)
    {
        int count = 0;
        foreach (var rawLine in rawLogs)
        {
            var entry = _parser.Parse(rawLine);
            if (entry != null)
            {
                foreach (var sink in _sinks)
                {
                    sink.Write(entry);
                }
                count++;
            }
        }
        return count;
    }
}
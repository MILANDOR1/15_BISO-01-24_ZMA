using LogHub.Core;
using LogHub.Sources;

namespace LogHub.Importers;

public abstract class BaseLogImporter
{
    protected readonly ILogParser Parser;
    protected readonly IEnumerable<ILogSink> Sinks;

    protected BaseLogImporter(ILogParser parser, IEnumerable<ILogSink> sinks)
    {
        Parser = parser;
        Sinks = sinks;
    }

    public int Import(ILogSource source)
    {
        int count = 0;
        foreach (var line in GetRawLines(source))
        {
            if (!Validate(line)) continue;
            var entry = Parser.Parse(line);
            if (entry != null)
            {
                foreach (var sink in Sinks) sink.Write(entry);
                count++;
            }
        }
        return count;
    }

    protected abstract IEnumerable<string> GetRawLines(ILogSource source);

    protected virtual bool Validate(string rawLine) => !string.IsNullOrWhiteSpace(rawLine);
}
using LogHub.Core;
using LogHub.Mediator;
using LogHub.Sources;

namespace LogHub.Importers;

public abstract class BaseLogImporter : IImporterControl
{
    protected readonly ILogParser Parser;
    protected readonly IEnumerable<ILogSink> Sinks;
    protected PipelineMediator? Mediator;
    private bool _paused;

    protected BaseLogImporter(ILogParser parser, IEnumerable<ILogSink> sinks)
    {
        Parser = parser;
        Sinks = sinks;
    }

    public void AttachMediator(PipelineMediator mediator)
    {
        Mediator = mediator;
        mediator.RegisterImporter(this);
    }

    public bool IsPaused => _paused;
    public void Pause() => _paused = true;
    public void Resume() => _paused = false;

    public int Import(ILogSource source)
    {
        int count = 0;
        foreach (var line in GetRawLines(source))
        {
            if (_paused) break;
            if (!Validate(line)) continue;
            var entry = Parser.Parse(line);
            if (entry == null) continue;
            foreach (var sink in Sinks) sink.Write(entry);
            Mediator?.ReportQueueLength(++count);
        }
        return count;
    }

    protected abstract IEnumerable<string> GetRawLines(ILogSource source);
    protected virtual bool Validate(string rawLine) => !string.IsNullOrWhiteSpace(rawLine);
}
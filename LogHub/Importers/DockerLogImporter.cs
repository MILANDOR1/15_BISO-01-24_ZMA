using LogHub.Core;
using LogHub.Observers;
using LogHub.Sources;

namespace LogHub.Importers;

public class DockerLogImporter : BaseLogImporter
{
    private readonly List<ILogObserver> _observers;

    public DockerLogImporter(ILogParser parser, IEnumerable<ILogSink> sinks, List<ILogObserver> observers) 
        : base(parser, sinks)
    {
        _observers = observers;
    }

    protected override IEnumerable<string> GetRawLines(ILogSource source) => source.ReadLines();

    // Переопределяем хук: отбрасываем строки без stdout/stderr
    protected override bool Validate(string rawLine)
    {
        if (!base.Validate(rawLine)) return false;
        return rawLine.Contains("stdout") || rawLine.Contains("stderr");
    }
}
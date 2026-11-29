using LogHub.Core;
using LogHub.Handlers;
using LogHub.Observers;
using LogHub.Sources;
namespace LogHub.Importers;
public class DockerLogImporter : BaseLogImporter
{
    private readonly LogHandler _handlerChain;
    private readonly List<ILogObserver> _observers;
    public DockerLogImporter(ILogParser parser, IEnumerable<ILogSink> sinks, List<ILogObserver> observers) : base(parser, sinks)
    {
        _observers = observers;
        var levelFilter = new LevelFilter("E");
        var sinkHandler = new SinkHandler(sinks);
        levelFilter.SetNext(sinkHandler);
        _handlerChain = levelFilter;
    }
    protected override IEnumerable<string> GetRawLines(ILogSource source) => source.ReadLines();
    public override int Import(ILogSource source)
    {
        int count = 0;
        foreach (var line in GetRawLines(source))
        {
            var entry = Parser.Parse(line);
            if (entry != null)
            {
                if (entry.Level == "E") foreach (var obs in _observers) obs.OnLogReceived(entry);
                _handlerChain.Handle(entry);
                count++;
            }
        }
        return count;
    }
}
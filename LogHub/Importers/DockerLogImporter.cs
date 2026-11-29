using LogHub.Core;
using LogHub.Sources;

namespace LogHub.Importers;

public class DockerLogImporter : BaseLogImporter
{
    public DockerLogImporter(ILogParser parser, IEnumerable<ILogSink> sinks) 
        : base(parser, sinks)
    {
    }

    protected override IEnumerable<string> GetRawLines(ILogSource source)
    {
        // Для Docker-логов мы просто читаем все строки из источника
        return source.ReadLines();
    }
}
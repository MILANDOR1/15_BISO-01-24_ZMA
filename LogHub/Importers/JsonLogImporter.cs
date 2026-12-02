using LogHub.Core;
using LogHub.Sources;

namespace LogHub.Importers;

public class JsonLogImporter : BaseLogImporter
{
    public JsonLogImporter(ILogParser parser, IEnumerable<ILogSink> sinks) : base(parser, sinks) { }

    protected override IEnumerable<string> GetRawLines(ILogSource source) => source.ReadLines();

    // Не переопределяет Validate, значит, работает хук по умолчанию
}
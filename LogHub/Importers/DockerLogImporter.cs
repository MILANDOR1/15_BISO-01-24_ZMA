using LogHub.Core; using LogHub.Sources;
namespace LogHub.Importers;
public class DockerLogImporter : BaseLogImporter
{
    public DockerLogImporter(ILogParser parser, IEnumerable<ILogSink> sinks) : base(parser, sinks) { }
    protected override IEnumerable<string> GetRawLines(ILogSource source) => source.ReadLines();
    protected override bool Validate(string rawLine) => base.Validate(rawLine) && (rawLine.Contains("stdout") || rawLine.Contains("stderr"));
}
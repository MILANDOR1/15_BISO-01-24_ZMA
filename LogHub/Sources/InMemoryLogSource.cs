namespace LogHub.Sources;

public class InMemoryLogSource : ILogSource
{
    private readonly List<string> _lines;
    public InMemoryLogSource(List<string> lines) => _lines = lines;
    public IEnumerable<string> ReadLines() => _lines;
}
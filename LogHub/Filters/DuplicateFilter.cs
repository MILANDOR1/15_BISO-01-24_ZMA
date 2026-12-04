using System.Text.Json;
using LogHub.Core;

namespace LogHub.Filters;

[FilterName("duplicate")]
public class DuplicateFilter : LogFilter
{
    private readonly HashSet<string> _seenMessages = new();

    public DuplicateFilter() { }

    public DuplicateFilter(JsonElement cfg) { }

    public override LogEntry? Handle(LogEntry entry)
    {
        if (_seenMessages.Contains(entry.Message)) return null;
        _seenMessages.Add(entry.Message);
        return base.Handle(entry);
    }
}
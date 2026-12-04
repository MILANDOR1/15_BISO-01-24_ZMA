using System.Text.Json;
using LogHub.Core;

namespace LogHub.Filters;

[FilterName("age")]
public class AgeFilter : LogFilter
{
    private readonly TimeSpan _maxAge;

    public AgeFilter() : this(TimeSpan.FromHours(1)) { }

    public AgeFilter(TimeSpan maxAge) => _maxAge = maxAge;

    public AgeFilter(JsonElement cfg) : this(
        cfg.TryGetProperty("maxAgeSeconds", out var v)
            ? TimeSpan.FromSeconds(v.GetInt32()) : TimeSpan.FromHours(1)) { }

    public override LogEntry? Handle(LogEntry entry)
    {
        if (DateTime.Now - entry.Timestamp > _maxAge) return null;
        return base.Handle(entry);
    }
}
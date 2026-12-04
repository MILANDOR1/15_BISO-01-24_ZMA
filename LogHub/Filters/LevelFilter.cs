using System.Text.Json;
using LogHub.Core;

namespace LogHub.Filters;

[FilterName("level")]
public class LevelFilter : LogFilter
{
    private readonly string _minLevel;

    public LevelFilter() : this("E") { }

    public LevelFilter(string minLevel) => _minLevel = minLevel;

    public LevelFilter(JsonElement cfg) : this(
        cfg.TryGetProperty("minLevel", out var v) ? v.GetString() ?? "E" : "E") { }

    public override LogEntry? Handle(LogEntry entry)
        => LogLevel.Rank(entry.Level) < LogLevel.Rank(_minLevel) ? null : base.Handle(entry);
}
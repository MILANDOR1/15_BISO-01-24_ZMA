namespace LogHub.Core;

public static class LogLevel
{
    private static readonly Dictionary<string, int> Ranks = new(StringComparer.OrdinalIgnoreCase)
    {
        ["T"] = 0, ["TRACE"] = 0,
        ["D"] = 1, ["DEBUG"] = 1,
        ["I"] = 2, ["INFO"] = 2,
        ["W"] = 3, ["WARNING"] = 3,
        ["E"] = 4, ["ERROR"] = 4,
        ["C"] = 5, ["CRITICAL"] = 5,
        ["F"] = 5, ["FATAL"] = 5
    };

    public static int Rank(string level) =>
        Ranks.TryGetValue((level ?? string.Empty).Trim(), out var r) ? r : 2;

    public static bool IsCritical(string level) => Rank(level) >= 5;
}
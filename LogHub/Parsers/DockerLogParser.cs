using System.Globalization;
using LogHub.Core;

namespace LogHub.Parsers;

public class DockerLogParser : ILogParser
{
    public LogEntry? Parse(string rawLine)
    {
        // Формат: 2026-11-27T10:00:01.456Z stderr E Ошибка подключения
        var parts = rawLine.Split(' ', 4, StringSplitOptions.RemoveEmptyEntries);
        
        if (parts.Length < 4) return null;

        try
        {
            return new LogEntry
            {
                Timestamp = DateTime.Parse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
                Stream = parts[1], // stdout или stderr
                Level = parts[2],  // F или E
                Message = parts[3]
            };
        }
        catch (FormatException)
        {
            return null;
        }
    }
}
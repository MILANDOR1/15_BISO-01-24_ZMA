namespace LogHub.Core;

public interface ILogParser
{
    LogEntry? Parse(string rawLine);
}
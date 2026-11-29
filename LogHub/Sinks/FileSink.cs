using LogHub.Core;

namespace LogHub.Sinks;

public class FileSink : ILogSink
{
    private readonly string _filePath;

    public FileSink(string filePath)
    {
        _filePath = filePath;
    }

    public void Write(LogEntry entry)
    {
        string line = $"{entry.Timestamp:O} | {entry.Stream} | {entry.Level} | {entry.Message}";
        File.AppendAllText(_filePath, line + Environment.NewLine);
    }
}
namespace LogHub.Core;

public class LogEntry
{
    public DateTime Timestamp { get; set; }
    public string Stream { get; set; } = string.Empty; // stdout или stderr
    public string Level { get; set; } = string.Empty;  // F (Info) или E (Error)
    public string Message { get; set; } = string.Empty;
}
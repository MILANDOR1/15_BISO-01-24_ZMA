using LogHub.Core;

namespace LogHub.Visitors;

public class ExceptionLogEntry : LogEntry
{
    public string StackTrace { get; set; } = string.Empty;

    public override void Accept(ILogEntryVisitor visitor) => visitor.Visit(this);
}
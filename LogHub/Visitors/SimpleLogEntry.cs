using LogHub.Core;

namespace LogHub.Visitors;

public class SimpleLogEntry : LogEntry
{
    public override void Accept(ILogEntryVisitor visitor) => visitor.Visit(this);
}
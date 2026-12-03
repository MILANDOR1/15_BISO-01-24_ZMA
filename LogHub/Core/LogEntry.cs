using LogHub.Visitors;

namespace LogHub.Core;

public abstract class LogEntry
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Stream { get; set; } = "stdout";
    public string Level { get; set; } = "I";
    public string Message { get; set; } = string.Empty;

    // Двойная диспетчеризация: конкретная запись сама решает,
    // какой Visit вызвать. В базовом классе — только абстрактная декларация.
    public abstract void Accept(ILogEntryVisitor visitor);
}
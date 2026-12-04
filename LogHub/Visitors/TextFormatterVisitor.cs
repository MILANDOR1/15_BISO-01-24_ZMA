namespace LogHub.Visitors;

public class TextFormatterVisitor : ILogEntryVisitor
{
    public void Visit(SimpleLogEntry entry) => Console.WriteLine($"[TEXT] {entry.Message}");
    public void Visit(ExceptionLogEntry entry) => Console.WriteLine($"[TEXT] ERROR: {entry.Message}\n{entry.StackTrace}");
    public void Visit(MetricLogEntry entry) => Console.WriteLine($"[TEXT] METRIC: {entry.Message} = {entry.Value}");
}
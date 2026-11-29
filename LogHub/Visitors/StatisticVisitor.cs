using LogHub.Core;
namespace LogHub.Visitors;
public class StatisticVisitor : ILogVisitor
{
    public int ErrorCount { get; private set; }
    public int InfoCount { get; private set; }
    public void Visit(LogEntry entry)
    {
        if (entry.Level == "E") ErrorCount++;
        else if (entry.Level == "F") InfoCount++;
    }
}
using LogHub.Core;
namespace LogHub.Visitors;
public interface ILogVisitor { void Visit(LogEntry entry); }
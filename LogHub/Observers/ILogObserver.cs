using LogHub.Core;
namespace LogHub.Observers;
public interface ILogObserver { void OnLogReceived(LogEntry entry); }
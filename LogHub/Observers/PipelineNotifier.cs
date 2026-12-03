using LogHub.Core;

namespace LogHub.Observers;

public enum NotifyMode { Push, Pull }

public interface ILogObserver { void OnEntryProcessed(LogEntry entry); }

public interface IPullObserver { void OnEntryAvailable(); }

public class PipelineNotifier
{
    private readonly List<ILogObserver> _push = new();
    private readonly List<IPullObserver> _pull = new();
    private readonly Queue<LogEntry> _buffer = new();

    public IDisposable Subscribe(ILogObserver o) { _push.Add(o); return new Unsub(this, o); }
    public IDisposable SubscribePull(IPullObserver o) { _pull.Add(o); return new UnsubPull(this, o); }

    public void Notify(LogEntry entry, NotifyMode mode)
    {
        if (mode == NotifyMode.Push)
            foreach (var o in _push.ToArray())
                try { o.OnEntryProcessed(entry); } catch { }
        else
        {
            _buffer.Enqueue(entry);
            foreach (var o in _pull.ToArray())
                try { o.OnEntryAvailable(); } catch { }
        }
    }

    public LogEntry? Pull() => _buffer.Count == 0 ? null : _buffer.Dequeue();

    private sealed class Unsub(PipelineNotifier n, ILogObserver o) : IDisposable
    { public void Dispose() => n._push.Remove(o); }

    private sealed class UnsubPull(PipelineNotifier n, IPullObserver o) : IDisposable
    { public void Dispose() => n._pull.Remove(o); }
}
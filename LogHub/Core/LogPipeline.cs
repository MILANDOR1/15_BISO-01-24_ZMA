using System.Text.Json;
using LogHub.Filters;
using LogHub.Observers;
using LogHub.Visitors;

namespace LogHub.Core;

public class LogPipeline
{
    private readonly LogFilter? _head;
    public PipelineNotifier Notifier { get; } = new();
    public NotifyMode Mode { get; set; } = NotifyMode.Push;
    public IReadOnlyList<LogEntry> Survivors { get; private set; } = new List<LogEntry>();

    public LogPipeline(IReadOnlyList<string> filterNames, JsonElement? pipelineCfg = null)
    {
        LogFilter? head = null, tail = null;
        foreach (var name in filterNames)
        {
            var f = FilterRegistry.Create(name, pipelineCfg);
            if (head == null) head = f; else tail!.SetNext(f);
            tail = f;
        }
        _head = head;
    }

    public IDisposable Subscribe(ILogObserver o) => Notifier.Subscribe(o);
    public IDisposable SubscribePull(IPullObserver o) => Notifier.SubscribePull(o);

    public void Process(IEnumerable<LogEntry> entries)
    {
        var survivors = new List<LogEntry>();
        foreach (var e in entries)
        {
            // Если есть цепочка фильтров — вызываем её, иначе пропускаем запись как есть
            LogEntry? result = _head != null ? _head.Handle(e) : e;
            
            // Если фильтр вернул null — запись отфильтрована, пропускаем
            if (result == null) continue;
            
            survivors.Add(result);
            Notifier.Notify(result, Mode);
        }
        Survivors = survivors;
    }

    public void ApplyVisitor(ILogEntryVisitor visitor)
    {
        foreach (var e in Survivors) e.Accept(visitor);
    }
}
using System.Text.Json;
using LogHub.Core;
using LogHub.Importers;
using LogHub.Mediator;
using LogHub.Observers;
using LogHub.Parsers;
using LogHub.Sinks;
using LogHub.Sources;
using LogHub.Visitors;
using Xunit;

namespace LogHubTests;

public class Pipeline7Tests
{
    private static LogEntry E(string level, string msg, DateTime? ts = null) =>
        new SimpleLogEntry { Level = level, Message = msg, Timestamp = ts ?? DateTime.Now };

    // --- ЦЕПОЧКА: каждый фильтр отдельно ---
    [Fact] public void Chain_LevelFilter_RemovesBelowMin()
    {
        var p = new LogPipeline(new[] { "level" });
        p.Process(new[] { E("I", "info"), E("E", "err") });
        Assert.Single(p.Survivors);
        Assert.Equal("err", p.Survivors[0].Message);
    }

    [Fact] public void Chain_AgeFilter_RemovesOld()
    {
        var p = new LogPipeline(new[] { "age" });
        p.Process(new[] { E("E", "old", DateTime.Now.AddDays(-2)), E("E", "fresh") });
        Assert.Single(p.Survivors);
    }

    [Fact] public void Chain_DuplicateFilter_RemovesDupes()
    {
        var p = new LogPipeline(new[] { "duplicate" });
        p.Process(new[] { E("E", "x"), E("E", "x") });
        Assert.Single(p.Survivors);
    }

    // --- Пустая цепочка пропускает всё ---
    [Fact] public void Chain_Empty_PassesAll()
    {
        var p = new LogPipeline(Array.Empty<string>());
        p.Process(new[] { E("I", "a"), E("T", "b") });
        Assert.Equal(2, p.Survivors.Count);
    }

    // --- Порядок из конфигурации влияет на результат ---
    // --- Порядок из конфигурации влияет на результат ---
    [Fact] public void Chain_OrderFromConfig_AffectsResult()
    {
        // Данные: два Info-"a" и один Error-"a"
        // minLevel по умолчанию = "E" (Error)
        var data = new[] { E("I", "a"), E("I", "a"), E("E", "a") };

        // Порядок: level → duplicate
        // level отбрасывает оба I-"a" (I < E), пропускает E-"a"
        // duplicate видит один E-"a" → 1 элемент
        var p1 = new LogPipeline(new[] { "level", "duplicate" });
        p1.Process(data);
        Assert.Single(p1.Survivors);

        // Порядок: duplicate → level
        // duplicate видит I-"a" (запоминает "a"), I-"a" (дубликат, отбрасывает), E-"a" (дубликат "a", отбрасывает)
        // Все отброшены → 0 элементов
        var p2 = new LogPipeline(new[] { "duplicate", "level" });
        p2.Process(data);
        Assert.Empty(p2.Survivors);
    }

    // --- Конфигурация управляет фильтрами ---
    [Fact] public void Chain_ConfigSectionDrivesFilter()
    {
        var json = """
            {
                "Pipeline": {
                    "Filters": ["level"],
                    "level": { "minLevel": "C" }
                }
            }
            """;
        var cfg = JsonDocument.Parse(json).RootElement.GetProperty("Pipeline");
        var p = new LogPipeline(new[] { "level" }, cfg);
        p.Process(new[] { E("E", "err"), E("C", "crit") });
        Assert.Single(p.Survivors);
    }

    // --- ПОСЕТИТЕЛЬ: каждый получает правильную перегрузку Visit ---
    private class RecordingVisitor : ILogEntryVisitor
    {
        public List<string> Seen { get; } = new();
        public void Visit(SimpleLogEntry e) => Seen.Add("simple");
        public void Visit(ExceptionLogEntry e) => Seen.Add("exception");
        public void Visit(MetricLogEntry e) => Seen.Add("metric");
    }

    [Fact] public void Visitor_EachEntry_HitsCorrectOverload()
    {
        var v = new RecordingVisitor();
        new SimpleLogEntry().Accept(v);
        new ExceptionLogEntry().Accept(v);
        new MetricLogEntry().Accept(v);
        Assert.Equal(new[] { "simple", "exception", "metric" }, v.Seen);
    }

    [Fact] public void Visitor_NewVisitor_NoChangesToEntries()
    {
        var v = new RecordingVisitor();
        var pipeline = new LogPipeline(new[] { "level" });
        pipeline.Process(new LogEntry[] { new MetricLogEntry { Level = "E", Value = 1 } });
        pipeline.ApplyVisitor(v);
        Assert.Contains("metric", v.Seen);
    }

    // --- НАБЛЮДАТЕЛЬ: отписка реализована и показана ---
    [Fact] public void Observer_CountsSurvivors()
    {
        var p = new LogPipeline(new[] { "level" });
        var c = new CountObserver();
        p.Subscribe(c);
        p.Process(new[] { E("E", "ok"), E("I", "drop") });
        Assert.Equal(1, c.Processed);
    }

    [Fact] public void Observer_Unsubscribed_ReceivesNothing()
    {
        var p = new LogPipeline(Array.Empty<string>());
        var c = new CountObserver();
        var sub = p.Subscribe(c);
        p.Process(new[] { E("E", "a") });
        sub.Dispose();
        p.Process(new[] { E("E", "b") });
        Assert.Equal(1, c.Processed);
    }

    // --- Исключение в одном наблюдателе не мешает остальным ---
    [Fact] public void Observer_ExceptionInOne_OthersStillWork()
    {
        var p = new LogPipeline(Array.Empty<string>());
        var boom = new CountObserver();
        p.Subscribe(boom);
        p.Subscribe(new ThrowingObserver());
        var after = new CountObserver();
        p.Subscribe(after);
        p.Process(new[] { E("E", "a"), E("E", "b") });
        Assert.Equal(2, boom.Processed);
        Assert.Equal(2, after.Processed);
    }

    private class ThrowingObserver : ILogObserver
    { public void OnEntryProcessed(LogEntry entry) => throw new InvalidOperationException(); }

    [Fact] public void Observer_CriticalAlerts()
    {
        var p = new LogPipeline(Array.Empty<string>());
        var a = new CriticalAlertObserver();
        p.Subscribe(a);
        p.Process(new[] { E("E", "err"), E("C", "disk full") });
        Assert.Single(a.Alerts);
    }

    // --- PUSH и PULL дают одинаковый результат на одних данных ---
    [Fact] public void PushAndPull_SameResultOnSameData()
    {
        var data = new[] { E("E", "a"), E("E", "b"), E("E", "c") };

        var push = new LogPipeline(new[] { "level" }) { Mode = NotifyMode.Push };
        var pc = new CountObserver(); push.Subscribe(pc);
        push.Process(data);

        var pull = new LogPipeline(new[] { "level" }) { Mode = NotifyMode.Pull };
        var pl = new PullCountObserver(pull.Notifier); pull.SubscribePull(pl);
        pull.Process(data);

        Assert.Equal(3, pc.Processed);
        Assert.Equal(pc.Processed, pl.Processed);
    }

    // --- МЕДИАТОР: конвейер приостанавливает импортёр, не имея на него ссылки ---
    [Fact] public void Mediator_PausesImporter_WithoutPipelineReference()
    {
        var mediator = new PipelineMediator(overloadThreshold: 2);
        var sink = new InMemorySink();
        var importer = new DockerLogImporter(new DockerLogParser(), new List<ILogSink> { sink });
        importer.AttachMediator(mediator);

        var source = new InMemoryLogSource(new List<string>
        {
            "2026-11-27T10:00:00.000Z stdout E a",
            "2026-11-27T10:00:01.000Z stdout E b",
            "2026-11-27T10:00:02.000Z stdout E c"
        });

        importer.Import(source);
        Assert.True(importer.IsPaused);
        Assert.Equal(2, sink.Entries.Count);
    }
}
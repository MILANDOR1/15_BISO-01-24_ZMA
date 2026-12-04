using System.Text.Json;
using LogHub.Core;
using LogHub.Observers;
using LogHub.Visitors;

var argsList = args.ToList();
var mode = argsList.Count > 0 ? argsList[0] : "--chain";

// Читаем конфигурацию конвейера
var cfgPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
JsonElement? pipelineCfg = null;
IReadOnlyList<string> filterNames = new[] { "level", "age", "duplicate" };

if (File.Exists(cfgPath))
{
    var doc = JsonDocument.Parse(File.ReadAllText(cfgPath));
    if (doc.RootElement.TryGetProperty("Pipeline", out var pipeline))
    {
        pipelineCfg = pipeline;
        if (pipeline.TryGetProperty("Filters", out var filters))
            filterNames = filters.EnumerateArray().Select(e => e.GetString()!).ToList();
    }
}

// Собираем конвейер
var logPipeline = new LogPipeline(filterNames, pipelineCfg);

// Подписчики-наблюдатели (push)
var countObserver = new CountObserver();
var criticalAlert = new CriticalAlertObserver();
var consoleObserver = new ConsoleObserver();

logPipeline.Subscribe(countObserver);
logPipeline.Subscribe(criticalAlert);
logPipeline.Subscribe(consoleObserver);

// Демо-данные
var entries = new LogEntry[]
{
    new SimpleLogEntry    { Level = "E", Message = "connection ok" },
    new ExceptionLogEntry { Level = "C", Message = "db down", StackTrace = "at Program.Main" },
    new MetricLogEntry    { Level = "I", Message = "cpu", Value = 0.8 },
    new SimpleLogEntry    { Level = "T", Message = "debug trace" },
    new SimpleLogEntry    { Level = "E", Message = "connection ok" }, // дубликат
};

logPipeline.Process(entries);

Console.WriteLine($"=== Survivors: {logPipeline.Survivors.Count} ===");
Console.WriteLine($"=== CountObserver: {countObserver.Processed} ===");
Console.WriteLine($"=== Critical alerts: {criticalAlert.Alerts.Count} ===");

if (argsList.Contains("--visitor"))
{
    Console.WriteLine("\n--- Visitor: Statistics ---");
    var stats = new StatisticsVisitor();
    logPipeline.ApplyVisitor(stats);
    Console.WriteLine($"simple={stats.SimpleCount} exc={stats.ExceptionCount} metric={stats.MetricCount}");

    Console.WriteLine("\n--- Visitor: TextFormatter ---");
    var fmt = new TextFormatterVisitor();
    logPipeline.ApplyVisitor(fmt);
}

if (argsList.Contains("--mediator"))
{
    Console.WriteLine("\n--- Mediator demo ---");
    Console.WriteLine("Mediator ready. Attach importer via AttachMediator().");
}
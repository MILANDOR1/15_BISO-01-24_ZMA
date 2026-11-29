using LogHub.Core;
using LogHub.Factories;
using LogHub.Facades;
using LogHub.Observers;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// Регистрируем фабрики
services.AddTransient<ILogParserFactory, DockerParserFactory>();
services.AddTransient<ISinkFactory, StandardSinkFactory>();

// Регистрируем наблюдателя
services.AddSingleton<ILogObserver, ConsoleErrorObserver>();
services.AddTransient<List<ILogObserver>>(provider => provider.GetServices<ILogObserver>().ToList());

// Регистрируем фасад
services.AddTransient<LogHubFacade>();

var serviceProvider = services.BuildServiceProvider();
var facade = serviceProvider.GetRequiredService<LogHubFacade>();

// Создаем тестовую папку
string testDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test_logs_8");
Directory.CreateDirectory(testDir);
File.WriteAllText(Path.Combine(testDir, "app.log"), "2026-11-27T10:00:00.123Z stdout F Info\n2026-11-27T10:00:01.456Z stderr E Error");

// Запускаем через Фасад
facade.Run(testDir, "output_8.txt", "docker");

Directory.Delete(testDir, true);

// Демонстрация Строителя (Builder)
var customLog = new LogHub.Builders.LogEntryBuilder()
    .WithTimestamp(DateTime.Now)
    .WithStream("stdout")
    .WithLevel("F")
    .WithMessage("Создано через Builder")
    .Build();
Console.WriteLine($"--- Builder Demo: {customLog.Message} ---");
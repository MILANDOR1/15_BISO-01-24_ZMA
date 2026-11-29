using LogHub.Core;
using LogHub.Parsers;
using LogHub.Sinks;
using Microsoft.Extensions.DependencyInjection;

// 1. Инициализация Синглтона конфигурации
var config = AppConfig.GetInstance("output.txt", "INFO");

// 2. Настройка DI-контейнера
var services = new ServiceCollection();

// Регистрируем парсер (Transient - создается каждый раз, когда нужен)
services.AddTransient<ILogParser, DockerLogParser>();

// Регистрируем приёмники (Singleton - один на всё приложение)
services.AddSingleton<ILogSink, FileSink>(provider => new FileSink(config.OutputFilePath));
services.AddSingleton<ILogSink, InMemorySink>();

// Регистрируем процессор
services.AddTransient<LogProcessor>();

// Собираем контейнер
var serviceProvider = services.BuildServiceProvider();

// 3. Получаем готовый процессор (все зависимости впрыснуты автоматически!)
var processor = serviceProvider.GetRequiredService<LogProcessor>();

// 4. Тестовые данные (логи Docker)
var rawLogs = new List<string>
{
    "2026-11-27T10:00:00.123Z stdout F Запуск приложения",
    "2026-11-27T10:00:01.456Z stderr E Ошибка подключения к БД",
    "2026-11-27T10:00:02.789Z stdout F Обработка запроса...",
    "Плохая строка, которая не парсится"
};

// 5. Запуск
Console.WriteLine("--- Запуск LogHub (DI version) ---");
int processed = processor.Process(rawLogs);
Console.WriteLine($"Обработано логов: {processed}");

// Для проверки достаем InMemorySink из контейнера
var memorySink = serviceProvider.GetServices<ILogSink>().OfType<InMemorySink>().First();
Console.WriteLine($"Логов в памяти: {memorySink.Entries.Count}");
using LogHub.Core;
using LogHub.Factories;
using LogHub.Importers;
using LogHub.Observers;
using LogHub.Sources;
using LogHub.Visitors;

namespace LogHub.Facades;

public class LogHubFacade
{
    private readonly ILogParserFactory _parserFactory;
    private readonly ISinkFactory _sinkFactory;
    private readonly List<ILogObserver> _observers;

    public LogHubFacade(ILogParserFactory parserFactory, ISinkFactory sinkFactory, List<ILogObserver> observers)
    {
        _parserFactory = parserFactory;
        _sinkFactory = sinkFactory;
        _observers = observers;
    }

    // Единая точка входа для всей системы
    public void Run(string sourcePath, string fileOutputPath, string parserType)
    {
        // 1. Создаем зависимости через фабрики
        var parser = _parserFactory.CreateParser(parserType);
        var fileSink = _sinkFactory.CreateFileSink(fileOutputPath);
        var consoleSink = _sinkFactory.CreateConsoleSink();
        var jsonAdapter = new LogHub.Adapters.JsonSinkAdapter();
        var sinks = new List<ILogSink> { fileSink, consoleSink, jsonAdapter };

        // 2. Собираем импортер
        var importer = new DockerLogImporter(parser, sinks, _observers);

        // 3. Создаем источник
        var source = new DirectoryLogSource(sourcePath);

        Console.WriteLine("--- Запуск LogHub (Facade Pattern) ---");
        
        // 4. Запускаем обработку
        int processed = importer.Import(source);
        Console.WriteLine($"Успешно обработано: {processed} логов.");

        // 5. Собираем статистику через Посетителя
        var visitor = new StatisticVisitor();
        // (Для простоты в фасаде мы не храним InMemorySink, но если нужно, можно добавить)
    }
}
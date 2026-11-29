using LogHub.Core;
using LogHub.Sources;

namespace LogHub.Importers;

public abstract class BaseLogImporter
{
    protected readonly ILogParser Parser;
    protected readonly IEnumerable<ILogSink> Sinks;

    protected BaseLogImporter(ILogParser parser, IEnumerable<ILogSink> sinks)
    {
        Parser = parser;
        Sinks = sinks;
    }

    // Шаблонный метод: задает скелет алгоритма
    public int Import(ILogSource source)
    {
        int processedCount = 0;
        
        // 1. Получаем сырые строки (реализация зависит от наследника)
        var rawLines = GetRawLines(source);

        // 2. Обрабатываем каждую строку
        foreach (var line in rawLines)
        {
            var entry = Parser.Parse(line);
            if (entry != null)
            {
                foreach (var sink in Sinks)
                {
                    sink.Write(entry);
                }
                processedCount++;
            }
        }

        return processedCount;
    }

    // Абстрактный шаг, который должны реализовать наследники
    protected abstract IEnumerable<string> GetRawLines(ILogSource source);
}
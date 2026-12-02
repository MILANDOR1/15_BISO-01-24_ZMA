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

    // Шаблонный метод — НЕ virtual
    public int Import(ILogSource source)
    {
        int count = 0;
        foreach (var line in GetRawLines(source))
        {
            if (!Validate(line)) continue; // Хук валидации

            var entry = Parser.Parse(line);
            if (entry != null)
            {
                foreach (var sink in Sinks) sink.Write(entry);
                count++;
            }
        }
        return count;
    }

    // Абстрактные шаги (наследники реализуют)
    protected abstract IEnumerable<string> GetRawLines(ILogSource source);

    // Хук (по умолчанию пропускает всё)
    protected virtual bool Validate(string rawLine)
    {
        return !string.IsNullOrWhiteSpace(rawLine);
    }
}
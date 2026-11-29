using LogHub.Core;
using LogHub.Parsers;
using LogHub.Sinks;

var rawLogs = new List<string>
{
    "2026-11-27T10:00:00.123Z stdout F Запуск приложения",
    "2026-11-27T10:00:01.456Z stderr E Ошибка подключения к БД",
    "2026-11-27T10:00:02.789Z stdout F Обработка запроса...",
    "Плохая строка, которая не парсится"
};

ILogParser parser = new DockerLogParser();
ILogSink fileSink = new FileSink("output.txt");
ILogSink memorySink = new InMemorySink();

foreach (var rawLine in rawLogs)
{
    var entry = parser.Parse(rawLine);
    if (entry != null)
    {
        fileSink.Write(entry);
        memorySink.Write(entry);
    }
}

Console.WriteLine($"Успешно обработано логов: {((InMemorySink)memorySink).Entries.Count}");
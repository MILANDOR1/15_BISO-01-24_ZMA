using LogHub.Core;
using System.Text.Json;

namespace LogHub.Adapters;

// Адаптер, который превращает наш LogEntry в JSON-строку 
// и куда-то её отправляет (например, в консоль)
public class JsonSinkAdapter : ILogSink
{
    public void Write(LogEntry entry)
    {
        // Адаптируем объект под формат JSON
        string json = JsonSerializer.Serialize(entry);
        Console.WriteLine($"[JSON ADAPTER] Отправлено: {json}");
    }
}
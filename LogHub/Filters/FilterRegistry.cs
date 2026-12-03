using System.Reflection;
using System.Text.Json;
using LogHub.Core;

namespace LogHub.Filters;

public static class FilterRegistry
{
    public static LogFilter Create(string name, JsonElement? pipelineCfg)
    {
        JsonElement? section = null;
        if (pipelineCfg is { } cfg && cfg.TryGetProperty(name, out var sec)) section = sec;

        var type = typeof(LogFilter).Assembly.GetTypes()
            .FirstOrDefault(t => !t.IsAbstract
                && typeof(LogFilter).IsAssignableFrom(t)
                && t.GetCustomAttribute<FilterNameAttribute>()?.Name == name)
            ?? throw new InvalidOperationException($"Фильтр '{name}' не зарегистрирован");

        var jsonCtor = type.GetConstructor(new[] { typeof(JsonElement) });
        if (jsonCtor != null && section is { } s)
            return (LogFilter)jsonCtor.Invoke(new object[] { s });

        return (LogFilter)Activator.CreateInstance(type)!;
    }
}
using LogHub.Core;
using LogHub.Parsers;

namespace LogHub.Factories;

public class DockerParserFactory : ILogParserFactory
{
    public ILogParser CreateParser(string type)
    {
        // В будущем можно добавить выбор: если type == "nginx", вернуть NginxParser
        if (type.ToLower() == "docker") return new DockerLogParser();
        
        throw new ArgumentException($"Неизвестный тип парсера: {type}");
    }
}
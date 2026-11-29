using LogHub.Core;

namespace LogHub.Factories;

public interface ILogParserFactory
{
    ILogParser CreateParser(string type);
}
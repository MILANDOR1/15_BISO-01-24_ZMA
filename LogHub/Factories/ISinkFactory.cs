using LogHub.Core;

namespace LogHub.Factories;

public interface ISinkFactory
{
    ILogSink CreateFileSink(string path);
    ILogSink CreateConsoleSink(); // Например, для вывода в консоль
}
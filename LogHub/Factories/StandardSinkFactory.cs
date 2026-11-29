using LogHub.Core;
using LogHub.Sinks;

namespace LogHub.Factories;

public class StandardSinkFactory : ISinkFactory
{
    public ILogSink CreateFileSink(string path) => new FileSink(path);
    
    // Нам нужен ConsoleSink, давай добавим его (это будет простой класс)
    public ILogSink CreateConsoleSink() => new ConsoleSink(); 
}
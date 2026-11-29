using LogHub.Core;
using LogHub.Parsers;
using LogHub.Sinks;
using Xunit;
using System.Collections.Generic;
using System.Linq;

namespace LogHubTests;

public class LogTests
{
    [Fact]
    public void Parse_ValidStdoutLog_ReturnsEntry()
    {
        var parser = new DockerLogParser();
        var line = "2026-11-27T10:00:00.123Z stdout F Запуск";
        var result = parser.Parse(line);
        Assert.NotNull(result);
        Assert.Equal("stdout", result.Stream);
    }

    [Fact]
    public void Parse_ValidStderrLog_ReturnsEntry()
    {
        var parser = new DockerLogParser();
        var line = "2026-11-27T10:00:01.456Z stderr E Ошибка";
        var result = parser.Parse(line);
        Assert.NotNull(result);
        Assert.Equal("stderr", result.Stream);
    }

    [Fact]
    public void Parse_InvalidLog_ReturnsNull()
    {
        var parser = new DockerLogParser();
        var line = "Непонятная строка";
        var result = parser.Parse(line);
        Assert.Null(result);
    }

    [Fact]
    public void InMemorySink_Write_SavesEntry()
    {
        var sink = new InMemorySink();
        var entry = new LogEntry { Message = "Test" };
        sink.Write(entry);
        Assert.Single(sink.Entries);
    }

    [Fact]
    public void Parser_DifferentiatesStreams()
    {
        var parser = new DockerLogParser();
        var stdoutLine = "2026-11-27T10:00:00.000Z stdout F Info";
        var stderrLine = "2026-11-27T10:00:01.000Z stderr E Error";
        Assert.Equal("stdout", parser.Parse(stdoutLine)?.Stream);
        Assert.Equal("stderr", parser.Parse(stderrLine)?.Stream);
    }

    [Fact]
    public void Parse_ValidLog_ParsesDateCorrectly()
    {
        var parser = new DockerLogParser();
        var line = "2026-11-27T10:00:00.123Z stdout F Info";
        var result = parser.Parse(line);
        Assert.NotNull(result);
        Assert.Equal(2026, result.Timestamp.Year);
    }

    [Fact]
    public void AppConfig_GetInstance_ReturnsSameInstance()
    {
        // Сброс перед тестом
        AppConfig.Reset(); 
        
        var config1 = AppConfig.GetInstance();
        var config2 = AppConfig.GetInstance();
        
        // Проверяем, что это один и тот же объект в памяти (Синглтон)
        Assert.Same(config1, config2);
    }

    [Fact]
    public void LogProcessor_ProcessWithMultipleSinks_WritesToAll()
    {
        // Arrange (Подготовка)
        var parser = new DockerLogParser();
        var sink1 = new InMemorySink();
        var sink2 = new InMemorySink();
        var processor = new LogProcessor(parser, new List<ILogSink> { sink1, sink2 });
        
        var logs = new List<string> { "2026-11-27T10:00:00.000Z stdout F Test" };

        // Act (Действие)
        var result = processor.Process(logs);

        // Assert (Проверка)
        Assert.Equal(1, result);
        Assert.Single(sink1.Entries);
        Assert.Single(sink2.Entries); // Проверяем, что сработали оба приёмника
    }
} // <--- ВОТ ЭТА СКОБКА ЗАКРЫВАЕТ КЛАСС
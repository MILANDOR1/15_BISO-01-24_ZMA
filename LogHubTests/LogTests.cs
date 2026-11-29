using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LogHub.Core;
using LogHub.Importers;
using LogHub.Parsers;
using LogHub.Sinks;
using LogHub.Sources;
using Xunit;

namespace LogHubTests;

public class LogTests
{
    // --- ТЕСТЫ ИЗ ПР4 (Базовые) ---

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

    // --- ТЕСТЫ ИЗ ПР5 (DI и Синглтон) ---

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
        // Arrange
        var parser = new DockerLogParser();
        var sink1 = new InMemorySink();
        var sink2 = new InMemorySink();
        var processor = new LogProcessor(parser, new List<ILogSink> { sink1, sink2 });
        var logs = new List<string> { "2026-11-27T10:00:00.000Z stdout F Test" };

        // Act
        var result = processor.Process(logs);

        // Assert
        Assert.Equal(1, result);
        Assert.Single(sink1.Entries);
        Assert.Single(sink2.Entries);
    }

    // --- ТЕСТЫ ИЗ ПР6 (Итератор и Импортер) ---

    [Fact]
    public void FileSystemIterator_FindsAllLogFiles()
    {
        // Создаем временную папку с файлами
        string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        File.WriteAllText(Path.Combine(tempDir, "test1.log"), "line1");
        File.WriteAllText(Path.Combine(tempDir, "test2.log"), "line2");
        File.WriteAllText(Path.Combine(tempDir, "ignore.txt"), "should not be found");

        var iterator = new FileSystemIterator(tempDir);
        var files = iterator.ToList();

        Assert.Equal(2, files.Count);
        Assert.All(files, f => Assert.EndsWith(".log", f));

        // Уборка
        Directory.Delete(tempDir, true);
    }

    [Fact]
    public void DockerLogImporter_ImportsFromSource()
    {
        // Arrange
        var parser = new DockerLogParser();
        var sink = new InMemorySink();
        var importer = new DockerLogImporter(parser, new List<ILogSink> { sink });
        
        var fakeSource = new FakeLogSource(new List<string> 
        { 
            "2026-11-27T10:00:00.000Z stdout F Test" 
        });

        // Act
        var result = importer.Import(fakeSource);

        // Assert
        Assert.Equal(1, result);
        Assert.Single(sink.Entries);
    }
}

// Вспомогательный класс для тестов (вне класса LogTests)
public class FakeLogSource : ILogSource
{
    private readonly List<string> _lines;
    public FakeLogSource(List<string> lines) => _lines = lines;
    public IEnumerable<string> ReadLines() => _lines;
}
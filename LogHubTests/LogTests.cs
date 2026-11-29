using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LogHub.Core;
using LogHub.Importers;
using LogHub.Parsers;
using LogHub.Sinks;
using LogHub.Sources;
using LogHub.Visitors;
using LogHub.Observers; // Для тестов цепочки
using Xunit;

namespace LogHubTests;

public class LogTests
{
    // --- ТЕСТЫ ПР4 ---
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

    // --- ТЕСТЫ ПР5 ---
    [Fact]
    public void AppConfig_GetInstance_ReturnsSameInstance()
    {
        AppConfig.Reset(); 
        var config1 = AppConfig.GetInstance();
        var config2 = AppConfig.GetInstance();
        Assert.Same(config1, config2);
    }

    [Fact]
    public void LogProcessor_ProcessWithMultipleSinks_WritesToAll()
    {
        var parser = new DockerLogParser();
        var sink1 = new InMemorySink();
        var sink2 = new InMemorySink();
        var processor = new LogProcessor(parser, new List<ILogSink> { sink1, sink2 });
        var logs = new List<string> { "2026-11-27T10:00:00.000Z stdout F Test" };

        var result = processor.Process(logs);

        Assert.Equal(1, result);
        Assert.Single(sink1.Entries);
        Assert.Single(sink2.Entries);
    }

    // --- ТЕСТЫ ПР6 ---
    [Fact]
    public void FileSystemIterator_FindsAllLogFiles()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        File.WriteAllText(Path.Combine(tempDir, "test1.log"), "line1");
        File.WriteAllText(Path.Combine(tempDir, "test2.log"), "line2");
        File.WriteAllText(Path.Combine(tempDir, "ignore.txt"), "should not be found");

        var iterator = new FileSystemIterator(tempDir);
        var files = iterator.ToList();

        Assert.Equal(2, files.Count);
        Assert.All(files, f => Assert.EndsWith(".log", f));

        Directory.Delete(tempDir, true);
    }

    [Fact]
    public void DockerLogImporter_ImportsFromSource()
    {
        var parser = new DockerLogParser();
        var sink = new InMemorySink();
        var importer = new DockerLogImporter(parser, new List<ILogSink> { sink }, new List<ILogObserver>());
        
        // Лог уровня E, чтобы пройти фильтр
        var fakeSource = new FakeLogSource(new List<string> { "2026-11-27T10:00:00.000Z stderr E Test" });

        var result = importer.Import(fakeSource);

        Assert.Equal(1, result);
        Assert.Single(sink.Entries);
    }

    // --- ТЕСТЫ ПР7 ---
    [Fact]
    public void ChainOfResponsibility_FiltersByLevel()
    {
        var sink = new InMemorySink();
        var parser = new DockerLogParser();
        var importer = new DockerLogImporter(parser, new List<ILogSink> { sink }, new List<ILogObserver>());
        var fakeSource = new FakeLogSource(new List<string> 
        { 
            "2026-11-27T10:00:00.000Z stdout F Info",
            "2026-11-27T10:00:01.000Z stderr E Error" 
        });

        importer.Import(fakeSource);

        Assert.Single(sink.Entries);
        Assert.Equal("E", sink.Entries[0].Level);
    }

    [Fact]
    public void Visitor_CountsStatisticsCorrectly()
    {
        var visitor = new StatisticVisitor();
        var entries = new List<LogEntry>
        {
            new LogEntry { Level = "E" },
            new LogEntry { Level = "F" },
            new LogEntry { Level = "E" }
        };

        foreach (var entry in entries) visitor.Visit(entry);

        Assert.Equal(2, visitor.ErrorCount);
        Assert.Equal(1, visitor.InfoCount);
    }
}

public class FakeLogSource : ILogSource
{
    private readonly List<string> _lines;
    public FakeLogSource(List<string> lines) => _lines = lines;
    public IEnumerable<string> ReadLines() => _lines;
}
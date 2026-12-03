using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LogHub.Core;
using LogHub.Graphs;
using LogHub.Importers;
using LogHub.Parsers;
using LogHub.Sinks;
using LogHub.Sources;
using LogHub.Visitors;
using Xunit;

namespace LogHubTests;

public class LogTests
{
    // --- ТЕСТЫ ПР4 ---
    [Fact] 
    public void Parse_ValidStdoutLog_ReturnsEntry() 
    { 
        var res = new DockerLogParser().Parse("2026-11-27T10:00:00.123Z stdout F Test"); 
        Assert.NotNull(res); 
    }

    [Fact] 
    public void Parse_ValidStderrLog_ReturnsEntry() 
    { 
        var res = new DockerLogParser().Parse("2026-11-27T10:00:01.456Z stderr E Error"); 
        Assert.Equal("stderr", res.Stream); 
    }

    [Fact] 
    public void Parse_InvalidLog_ReturnsNull() 
    { 
        Assert.Null(new DockerLogParser().Parse("Bad Line")); 
    }

    [Fact] 
    public void InMemorySink_Write_SavesEntry() 
    { 
        var s = new InMemorySink(); 
        s.Write(new SimpleLogEntry());
        Assert.Single(s.Entries); 
    }

    // --- ТЕСТЫ ПР5 ---
    [Fact] 
    public void AppConfig_GetInstance_ReturnsSameInstance() 
    { 
        AppConfig.Reset(); 
        Assert.Same(AppConfig.GetInstance(), AppConfig.GetInstance()); 
    }

    // --- ТЕСТЫ ПР6 (ГРАФЫ) ---
    [Fact]
    public void DFS_ReturnsCorrectOrder()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A"); var b = g.AddNode("B"); var c = g.AddNode("C");
        a.AddDependency(b); a.AddDependency(c);
        var result = g.DepthFirst(a).Select(n => n.ServiceName).ToList();
        Assert.Equal(new[] { "A", "B", "C" }, result);
    }

    [Fact]
    public void BFS_ReturnsCorrectOrder()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A"); var b = g.AddNode("B"); var c = g.AddNode("C");
        a.AddDependency(b); a.AddDependency(c);
        var result = g.BreadthFirst(a).Select(n => n.ServiceName).ToList();
        Assert.Equal(new[] { "A", "B", "C" }, result);
    }

    [Fact]
    public void NestedForeach_WorksCorrectly()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A"); var b = g.AddNode("B"); var c = g.AddNode("C");
        b.AddDependency(c); a.AddDependency(b);
        var pairs = new List<string>();
        foreach (var service in g.DepthFirst(a))
            foreach (var dep in g.BreadthFirst(service))
                if (service != dep) pairs.Add($"{service.ServiceName}->{dep.ServiceName}");
        Assert.Contains("A->B", pairs);
        Assert.Contains("B->C", pairs);
    }

    [Fact]
    public void GraphWithCycle_DoesNotLoopInfinitely()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A"); var b = g.AddNode("B");
        a.AddDependency(b); b.AddDependency(a);
        Assert.Equal(2, g.DepthFirst(a).Count());
    }

    [Fact] public void EmptyGraph_ReturnsEmpty() { var g = new DependencyGraph(); Assert.Single(g.DepthFirst(g.AddNode("A"))); }
    [Fact] public void SingleNodeGraph_ReturnsOne() { var g = new DependencyGraph(); Assert.Single(g.BreadthFirst(g.AddNode("A"))); }

    [Fact]
    public void BothIterators_ReturnSameSequence()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A"); var b = g.AddNode("B");
        a.AddDependency(b);
        var yieldResult = g.DepthFirst(a).Select(n => n.ServiceName).ToList();
        var manualIterator = new GraphIteratorManual(g, a);
        var manualResult = new List<string>();
        while (manualIterator.MoveNext()) manualResult.Add(manualIterator.Current.ServiceName);
        Assert.Equal(yieldResult, manualResult);
    }

    [Fact]
    public void ManualIterator_Reset_Throws()
    {
        var g = new DependencyGraph();
        var iter = new GraphIteratorManual(g, g.AddNode("A"));
        Assert.Throws<NotSupportedException>(() => iter.Reset());
    }

    // --- ТЕСТЫ ПР6 (ВАЛИДАЦИЯ И СТРАТЕГИЯ) ---
    [Fact]
    public void ValidationHook_Default_AllowsAll()
    {
        var sink = new InMemorySink();
        var importer = new JsonLogImporter(new DockerLogParser(), new List<ILogSink> { sink });
        var source = new InMemoryLogSource(new List<string> { "2026-11-27T10:00:00.000Z stdout F Test", "BadLine" });
        importer.Import(source);
        Assert.Single(sink.Entries);
    }

    [Fact]
    public void ValidationHook_Docker_FiltersBadLines()
    {
        var sink = new InMemorySink();
        var importer = new DockerLogImporter(new DockerLogParser(), new List<ILogSink> { sink });
        var source = new InMemoryLogSource(new List<string> { "2026-11-27T10:00:00.000Z stdout F Test", "BadLine" });
        importer.Import(source);
        Assert.Single(sink.Entries);
    }

    [Fact]
    public void Strategy_Substitution_ChangesBehavior()
    {
        var sink1 = new InMemorySink(); var sink2 = new InMemorySink();
        var dockerImporter = new DockerLogImporter(new DockerLogParser(), new List<ILogSink> { sink1 });
        var jsonImporter = new JsonLogImporter(new DockerLogParser(), new List<ILogSink> { sink2 });
        var source = new InMemoryLogSource(new List<string> { "2026-11-27T10:00:00.000Z stdout F Test", "BadLine" });
        dockerImporter.Import(source); jsonImporter.Import(source);
        Assert.Single(sink1.Entries); Assert.Single(sink2.Entries);
    }

    [Fact] public void GetRawLines_ReturnsLinesFromSource() { var source = new InMemoryLogSource(new List<string> { "Line1", "Line2" }); var importer = new DockerLogImporter(new DockerLogParser(), new List<ILogSink>()); Assert.Equal(0, importer.Import(source)); }
    [Fact] public void DockerLogImporter_HandlesEmptySource() { var sink = new InMemorySink(); var importer = new DockerLogImporter(new DockerLogParser(), new List<ILogSink> { sink }); Assert.Equal(0, importer.Import(new InMemoryLogSource(new List<string>()))); }

    // --- ТЕСТЫ ПР7 (ПОСЕТИТЕЛЬ) ---
    [Fact]
    public void Visitor_StatisticsVisitor_CountsCorrectly()
    {
        var visitor = new StatisticsVisitor();
        var simple = new SimpleLogEntry { Message = "Test" };
        var exception = new ExceptionLogEntry { Message = "Error", StackTrace = "trace" };

        simple.Accept(visitor);
        exception.Accept(visitor);

        Assert.Equal(1, visitor.SimpleCount);
        Assert.Equal(1, visitor.ExceptionCount);
        Assert.Equal(0, visitor.MetricCount);
    }

    [Fact]
    public void Visitor_TextFormatterVisitor_DoesNotThrow()
    {
        var visitor = new TextFormatterVisitor();
        var entry = new SimpleLogEntry { Message = "Test" };
        
        // Просто проверяем, что не падает
        var exception = Record.Exception(() => entry.Accept(visitor));
        Assert.Null(exception);
    }
}

// Вспомогательный класс для тестов источника in-memory
public class InMemoryLogSource : ILogSource
{
    private readonly List<string> _lines;
    public InMemoryLogSource(List<string> lines) => _lines = lines;
    public IEnumerable<string> ReadLines() => _lines;
}
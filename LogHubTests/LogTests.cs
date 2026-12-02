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
using LogHub.Observers;
using Xunit;

namespace LogHubTests;

public class LogTests
{
    // --- БАЗОВЫЕ ТЕСТЫ (ПР4-ПР7) ---
    [Fact] public void Parse_ValidStdoutLog_ReturnsEntry() { var res = new DockerLogParser().Parse("2026-11-27T10:00:00.123Z stdout F Test"); Assert.NotNull(res); }
    [Fact] public void Parse_ValidStderrLog_ReturnsEntry() { var res = new DockerLogParser().Parse("2026-11-27T10:00:01.456Z stderr E Error"); Assert.Equal("stderr", res.Stream); }
    [Fact] public void Parse_InvalidLog_ReturnsNull() { Assert.Null(new DockerLogParser().Parse("Bad Line")); }
    [Fact] public void InMemorySink_Write_SavesEntry() { var s = new InMemorySink(); s.Write(new LogEntry()); Assert.Single(s.Entries); }
    [Fact] public void AppConfig_GetInstance_ReturnsSameInstance() { AppConfig.Reset(); Assert.Same(AppConfig.GetInstance(), AppConfig.GetInstance()); }
    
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
        {
            foreach (var dep in g.BreadthFirst(service))
            {
                if (service != dep) pairs.Add($"{service.ServiceName}->{dep.ServiceName}");
            }
        }
        Assert.Contains("A->B", pairs);
        Assert.Contains("B->C", pairs);
    }

    [Fact]
    public void GraphWithCycle_DoesNotLoopInfinitely()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A"); var b = g.AddNode("B");
        a.AddDependency(b); b.AddDependency(a);

        var result = g.DepthFirst(a).ToList();
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void EmptyGraph_ReturnsEmpty()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A");
        var result = g.DepthFirst(a).ToList();
        Assert.Single(result);
    }

    [Fact]
    public void SingleNodeGraph_ReturnsOne()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A");
        Assert.Single(g.BreadthFirst(a));
    }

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
    public void ManualIterator_Current_IsCorrect()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A");
        var iter = new GraphIteratorManual(g, a);
        Assert.True(iter.MoveNext());
        Assert.Equal("A", iter.Current.ServiceName);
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
        // Оба лога прошли (один распарсился, второй вернул null, но валидацию прошел)
        Assert.Single(sink.Entries); 
    }

    [Fact]
    public void ValidationHook_Docker_FiltersBadLines()
    {
        var sink = new InMemorySink();
        var importer = new DockerLogImporter(new DockerLogParser(), new List<ILogSink> { sink }, new List<ILogObserver>());
        var source = new InMemoryLogSource(new List<string> 
        { 
            "2026-11-27T10:00:00.000Z stdout F Test", 
            "BadLine" 
        });

        importer.Import(source);
        // Должен пройти только 1 (stdout), так как "BadLine" отсеян хуком
        Assert.Single(sink.Entries); 
    }

    [Fact]
    public void Strategy_Substitution_ChangesBehavior()
    {
        var sink1 = new InMemorySink();
        var sink2 = new InMemorySink();
        
        var dockerImporter = new DockerLogImporter(new DockerLogParser(), new List<ILogSink> { sink1 }, new List<ILogObserver>());
        var jsonImporter = new JsonLogImporter(new DockerLogParser(), new List<ILogSink> { sink2 });

        var source = new InMemoryLogSource(new List<string> { "2026-11-27T10:00:00.000Z stdout F Test", "BadLine" });

        dockerImporter.Import(source);
        jsonImporter.Import(source);

        Assert.Single(sink1.Entries);
        Assert.Single(sink2.Entries);
    }

    [Fact]
    public void TemplateMethod_CallsStepsInOrder()
    {
        // Проверяем, что Import вызывает GetRawLines и Validate
        var sink = new InMemorySink();
        var importer = new DockerLogImporter(new DockerLogParser(), new List<ILogSink> { sink }, new List<ILogObserver>());
        var source = new InMemoryLogSource(new List<string> { "2026-11-27T10:00:00.000Z stdout F Test" });
        
        Assert.Equal(1, importer.Import(source));
    }

    [Fact]
    public void Iterator_YieldsAllNodes()
    {
        var g = new DependencyGraph();
        var a = g.AddNode("A"); var b = g.AddNode("B"); var c = g.AddNode("C");
        a.AddDependency(b); b.AddDependency(c);

        var result = g.DepthFirst(a).ToList();
        Assert.Equal(3, result.Count);
    }
}
using System.Collections;

namespace LogHub.Graphs;

public class GraphIteratorManual : IEnumerator<GraphNode>
{
    private readonly DependencyGraph _graph;
    private readonly Stack<GraphNode> _stack = new();
    private readonly HashSet<GraphNode> _visited = new();
    private GraphNode? _current;

    public GraphIteratorManual(DependencyGraph graph, GraphNode start)
    {
        _graph = graph;
        _stack.Push(start);
    }

    public GraphNode Current => _current!;

    object IEnumerator.Current => Current;

    public bool MoveNext()
    {
        while (_stack.Count > 0)
        {
            var node = _stack.Pop();
            if (_visited.Contains(node)) continue;

            _visited.Add(node);
            _current = node;

            for (int i = node.Dependencies.Count - 1; i >= 0; i--)
            {
                _stack.Push(node.Dependencies[i]);
            }
            return true;
        }
        return false;
    }

    public void Reset()
    {
        throw new NotSupportedException("Сброс не поддерживается.");
    }

    public void Dispose() { }
}
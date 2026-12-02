namespace LogHub.Graphs;

public class DependencyGraph
{
    public List<GraphNode> Nodes { get; } = new();

    public GraphNode AddNode(string name)
    {
        var node = new GraphNode(name);
        Nodes.Add(node);
        return node;
    }

    // Обход в глубину (DFS)
    public IEnumerable<GraphNode> DepthFirst(GraphNode start)
    {
        var visited = new HashSet<GraphNode>();
        var stack = new Stack<GraphNode>();
        stack.Push(start);

        while (stack.Count > 0)
        {
            var node = stack.Pop();
            if (visited.Contains(node)) continue;

            visited.Add(node);
            yield return node;

            // Добавляем зависимости в стек в обратном порядке, 
            // чтобы сохранить прямой порядок обхода
            for (int i = node.Dependencies.Count - 1; i >= 0; i--)
            {
                stack.Push(node.Dependencies[i]);
            }
        }
    }

    // Обход в ширину (BFS)
    public IEnumerable<GraphNode> BreadthFirst(GraphNode start)
    {
        var visited = new HashSet<GraphNode>();
        var queue = new Queue<GraphNode>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            if (visited.Contains(node)) continue;

            visited.Add(node);
            yield return node;

            foreach (var dep in node.Dependencies)
            {
                queue.Enqueue(dep);
            }
        }
    }
}
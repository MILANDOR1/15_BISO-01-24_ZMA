namespace LogHub.Graphs;

public class GraphNode
{
    public string ServiceName { get; }
    public List<GraphNode> Dependencies { get; } = new();

    public GraphNode(string serviceName)
    {
        ServiceName = serviceName;
    }

    public void AddDependency(GraphNode node)
    {
        Dependencies.Add(node);
    }
}
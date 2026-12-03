namespace LogHub.Filters;

[AttributeUsage(AttributeTargets.Class)]
public sealed class FilterNameAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
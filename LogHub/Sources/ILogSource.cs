namespace LogHub.Sources;

public interface ILogSource
{
    IEnumerable<string> ReadLines();
}
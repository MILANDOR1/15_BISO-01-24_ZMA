using System.Collections;
namespace LogHub.Sources;
public class FileSystemIterator : IEnumerable<string>
{
    private readonly string _rootPath;
    public FileSystemIterator(string rootPath) => _rootPath = rootPath;
    public IEnumerator<string> GetEnumerator()
    {
        if (!Directory.Exists(_rootPath)) yield break;
        foreach (var file in Directory.EnumerateFiles(_rootPath, "*.log", SearchOption.AllDirectories)) yield return file;
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
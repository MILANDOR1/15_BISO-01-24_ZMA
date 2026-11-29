namespace LogHub.Sources;

public class DirectoryLogSource : ILogSource
{
    private readonly string _path;

    public DirectoryLogSource(string path)
    {
        _path = path;
    }

    public IEnumerable<string> ReadLines()
    {
        var iterator = new FileSystemIterator(_path);
        foreach (var filePath in iterator)
        {
            // Читаем каждую строку из найденного файла
            foreach (var line in File.ReadLines(filePath))
            {
                yield return line;
            }
        }
    }
}
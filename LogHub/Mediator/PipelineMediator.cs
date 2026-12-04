namespace LogHub.Mediator;

public class PipelineMediator(int overloadThreshold = 5)
{
    private readonly List<IImporterControl> _importers = new();

    public int OverloadThreshold { get; } = overloadThreshold;
    public bool IsOverloaded { get; private set; }

    public void RegisterImporter(IImporterControl importer) => _importers.Add(importer);

    // Конвейер сообщает ТОЛЬКО посреднику длину очереди.
    // Ссылки на импортёр у конвейера нет — это и есть суть паттерна.
    public void ReportQueueLength(int length)
    {
        IsOverloaded = length >= OverloadThreshold;
        foreach (var i in _importers)
        {
            if (IsOverloaded) i.Pause(); else i.Resume();
        }
    }
}
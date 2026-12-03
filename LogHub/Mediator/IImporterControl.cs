namespace LogHub.Mediator;

public interface IImporterControl
{
    void Pause();
    void Resume();
    bool IsPaused { get; }
}
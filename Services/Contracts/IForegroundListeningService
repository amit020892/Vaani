namespace Vaani.Services;

public interface IForegroundListeningService
{
    bool IsRunning { get; }
    Task StartAsync(string statusText = "Listening in background...");
    void UpdateStatus(string statusText);
    void Stop();
}
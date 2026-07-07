namespace assessment2526.Services;

public interface IAudioNoteService
{
    bool IsRecording { get; }
    Task StartRecordingAsync(CancellationToken cancellationToken = default);
    Task<string> StopRecordingAsync(CancellationToken cancellationToken = default);
    Task PlayAsync(string audioPath, CancellationToken cancellationToken = default);
    Task StopPlaybackAsync();
}

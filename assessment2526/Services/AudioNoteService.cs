using Microsoft.Maui.ApplicationModel;

#if ANDROID
using Android.Media;
#endif

namespace assessment2526.Services;

public class AudioNoteService : IAudioNoteService
{
#if ANDROID
    private MediaRecorder? _recorder;
    private MediaPlayer? _player;
    private string? _currentRecordingPath;
#endif

    public bool IsRecording
    {
#if ANDROID
        get => _recorder != null;
#else
        get => false;
#endif
    }

    public async Task StartRecordingAsync(CancellationToken cancellationToken = default)
    {
#if ANDROID
        if (_recorder != null)
            throw new InvalidOperationException("Recording is already in progress.");

        await StopPlaybackAsync();

        var permission = await Permissions.CheckStatusAsync<Permissions.Microphone>();
        if (permission != PermissionStatus.Granted)
            permission = await Permissions.RequestAsync<Permissions.Microphone>();

        if (permission != PermissionStatus.Granted)
            throw new InvalidOperationException("Microphone permission was not granted.");

        var fileName = $"voice_note_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.m4a";
        _currentRecordingPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

        _recorder = new MediaRecorder();
        _recorder.SetAudioSource(AudioSource.Mic);
        _recorder.SetOutputFormat(OutputFormat.Mpeg4);
        _recorder.SetAudioEncoder(AudioEncoder.Aac);
        _recorder.SetAudioSamplingRate(44100);
        _recorder.SetAudioEncodingBitRate(128000);
        _recorder.SetOutputFile(_currentRecordingPath);
        _recorder.Prepare();
        _recorder.Start();
#else
        throw new NotSupportedException("Audio recording is currently supported on Android only.");
#endif
    }

    public async Task<string> StopRecordingAsync(CancellationToken cancellationToken = default)
    {
#if ANDROID
        if (_recorder == null || string.IsNullOrWhiteSpace(_currentRecordingPath))
            throw new InvalidOperationException("No recording is currently active.");

        try
        {
            _recorder.Stop();
        }
        catch
        {
            if (File.Exists(_currentRecordingPath))
                File.Delete(_currentRecordingPath);

            throw new InvalidOperationException("Recording failed. Try speaking for longer and try again.");
        }
        finally
        {
            ReleaseRecorder();
        }

        var completedPath = _currentRecordingPath;
        _currentRecordingPath = null;

        if (string.IsNullOrWhiteSpace(completedPath))
            throw new InvalidOperationException("Recording could not be saved.");

        var fileInfo = new FileInfo(completedPath);
        if (!fileInfo.Exists || fileInfo.Length < 1024)
        {
            if (fileInfo.Exists)
                fileInfo.Delete();
            throw new InvalidOperationException("Recording is too short. Hold record a little longer and try again.");
        }

        return completedPath;
#else
        throw new NotSupportedException("Audio recording is currently supported on Android only.");
#endif
    }

    public async Task PlayAsync(string audioPath, CancellationToken cancellationToken = default)
    {
#if ANDROID
        if (string.IsNullOrWhiteSpace(audioPath) || !File.Exists(audioPath))
            throw new InvalidOperationException("Audio file is missing.");

        await StopPlaybackAsync();

        _player = new MediaPlayer();
        _player.SetDataSource(audioPath);
        _player.Prepare();
        _player.Start();
#else
        throw new NotSupportedException("Audio playback is currently supported on Android only.");
#endif
    }

    public async Task StopPlaybackAsync()
    {
#if ANDROID
        if (_player == null)
        {
            return;
        }

        if (_player.IsPlaying)
            _player.Stop();

        ReleasePlayer();
#else
        await Task.CompletedTask;
#endif
    }

#if ANDROID
    private void ReleaseRecorder()
    {
        if (_recorder == null)
            return;

        try { _recorder.Reset(); } catch { }
        _recorder.Release();
        _recorder = null;
    }

    private void ReleasePlayer()
    {
        if (_player == null)
            return;

        try { _player.Reset(); } catch { }
        _player.Release();
        _player = null;
    }
#endif
}

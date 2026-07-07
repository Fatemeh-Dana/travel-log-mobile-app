using Microsoft.Maui.Media;

namespace assessment2526.Services;

public class TextToSpeechService : ITextToSpeechService
{
    public Task SpeakAsync(string text, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Task.CompletedTask;

        return TextToSpeech.Default.SpeakAsync(text, cancelToken: cancellationToken);
    }
}

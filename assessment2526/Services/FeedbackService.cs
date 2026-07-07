namespace assessment2526.Services;

public class FeedbackService : IFeedbackService
{
    public void Success()
    {
        try
        {
            HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
        }
        catch
        {
            try { Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(80)); }
            catch { }
        }
    }
}
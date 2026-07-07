namespace assessment2526.Services;

public interface IAppSettingsService
{
    IReadOnlyList<string> ThemeOptions { get; }
    IReadOnlyList<string> TextSizeOptions { get; }
    string ThemePreference { get; }
    string TextSizePreference { get; }

    void ApplySavedPreferences();
    void SetTheme(string themePreference);
    void SetTextSize(string textSizePreference);
    void Reset();
}

namespace assessment2526.Services;

public class AppSettingsService : IAppSettingsService
{
    private const string ThemeKey = "app_theme";
    private const string TextSizeKey = "app_text_size";

    private const string FollowDeviceTheme = "Follow Device";
    private const string LightTheme = "Light";
    private const string DarkTheme = "Dark";

    private const string DefaultTextSize = "Default";
    private const string LargeTextSize = "Large";
    private const string ExtraLargeTextSize = "Extra Large";

    private static readonly string[] ThemeOptionValues = [FollowDeviceTheme, LightTheme, DarkTheme];
    private static readonly string[] TextSizeOptionValues = [DefaultTextSize, LargeTextSize, ExtraLargeTextSize];

    public IReadOnlyList<string> ThemeOptions => ThemeOptionValues;
    public IReadOnlyList<string> TextSizeOptions => TextSizeOptionValues;

    public string ThemePreference => GetSavedTheme();
    public string TextSizePreference => GetSavedTextSize();

    public void ApplySavedPreferences()
    {
        ApplyTheme(GetSavedTheme());
        ApplyTextSize(GetSavedTextSize());
    }

    public void SetTheme(string themePreference)
    {
        var selectedTheme = ThemeOptionValues.Contains(themePreference)
            ? themePreference
            : FollowDeviceTheme;

        Preferences.Default.Set(ThemeKey, selectedTheme);
        ApplyTheme(selectedTheme);
    }

    public void SetTextSize(string textSizePreference)
    {
        var selectedTextSize = TextSizeOptionValues.Contains(textSizePreference)
            ? textSizePreference
            : DefaultTextSize;

        Preferences.Default.Set(TextSizeKey, selectedTextSize);
        ApplyTextSize(selectedTextSize);
    }

    public void Reset()
    {
        SetTheme(FollowDeviceTheme);
        SetTextSize(DefaultTextSize);
    }

    private static string GetSavedTheme()
    {
        return Preferences.Default.Get(ThemeKey, FollowDeviceTheme);
    }

    private static string GetSavedTextSize()
    {
        return Preferences.Default.Get(TextSizeKey, DefaultTextSize);
    }

    private static void ApplyTheme(string themePreference)
    {
        if (Application.Current == null)
            return;

        Application.Current.UserAppTheme = themePreference switch
        {
            LightTheme => AppTheme.Light,
            DarkTheme => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };
    }

    private static void ApplyTextSize(string textSizePreference)
    {
        var resources = Application.Current?.Resources;
        if (resources == null)
            return;

        var fontSet = textSizePreference switch
        {
            LargeTextSize => new FontScale(
                Hero: 34,
                TitleLarge: 30,
                Title: 28,
                BodyLarge: 19,
                Section: 18,
                Button: 17,
                Body: 16,
                BodySmall: 15,
                Caption: 14,
                Tiny: 9),
            ExtraLargeTextSize => new FontScale(
                Hero: 38,
                TitleLarge: 34,
                Title: 32,
                BodyLarge: 21,
                Section: 20,
                Button: 19,
                Body: 18,
                BodySmall: 17,
                Caption: 16,
                Tiny: 11),
            _ => new FontScale(
                Hero: 30,
                TitleLarge: 26,
                Title: 24,
                BodyLarge: 17,
                Section: 16,
                Button: 15,
                Body: 14,
                BodySmall: 13,
                Caption: 12,
                Tiny: 7)
        };

        resources["FontSizeHero"] = fontSet.Hero;
        resources["FontSizeTitleLarge"] = fontSet.TitleLarge;
        resources["FontSizeTitle"] = fontSet.Title;
        resources["FontSizeBodyLarge"] = fontSet.BodyLarge;
        resources["FontSizeSection"] = fontSet.Section;
        resources["FontSizeButton"] = fontSet.Button;
        resources["FontSizeBody"] = fontSet.Body;
        resources["FontSizeBodySmall"] = fontSet.BodySmall;
        resources["FontSizeCaption"] = fontSet.Caption;
        resources["FontSizeTiny"] = fontSet.Tiny;
    }

    private readonly record struct FontScale(
        double Hero,
        double TitleLarge,
        double Title,
        double BodyLarge,
        double Section,
        double Button,
        double Body,
        double BodySmall,
        double Caption,
        double Tiny);
}

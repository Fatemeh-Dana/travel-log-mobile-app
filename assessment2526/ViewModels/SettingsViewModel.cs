using System.Windows.Input;
using assessment2526.Services;

namespace assessment2526.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    private readonly IAppSettingsService _appSettingsService;
    private string _selectedTheme;
    private string _selectedTextSize;

    public IReadOnlyList<string> ThemeOptions => _appSettingsService.ThemeOptions;
    public IReadOnlyList<string> TextSizeOptions => _appSettingsService.TextSizeOptions;

    public string SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (!SetProperty(ref _selectedTheme, value))
                return;

            _appSettingsService.SetTheme(value);
        }
    }

    public string SelectedTextSize
    {
        get => _selectedTextSize;
        set
        {
            if (!SetProperty(ref _selectedTextSize, value))
                return;

            _appSettingsService.SetTextSize(value);
        }
    }

    public ICommand ResetPreferencesCommand { get; }

    public SettingsViewModel(IAppSettingsService appSettingsService)
    {
        _appSettingsService = appSettingsService;
        _selectedTheme = appSettingsService.ThemePreference;
        _selectedTextSize = appSettingsService.TextSizePreference;
        ResetPreferencesCommand = new Command(ResetPreferences);
    }

    private void ResetPreferences()
    {
        _appSettingsService.Reset();
        SelectedTheme = _appSettingsService.ThemePreference;
        SelectedTextSize = _appSettingsService.TextSizePreference;
    }
}

using assessment2526.Services;

namespace assessment2526
{
    public partial class App : Application
    {
        private readonly MainPage _mainPage;
        private readonly IAppSettingsService _appSettingsService;

        public App(MainPage mainPage, IAppSettingsService appSettingsService)
        {
            InitializeComponent();
            _mainPage = mainPage;
            _appSettingsService = appSettingsService;
            _appSettingsService.ApplySavedPreferences();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(_mainPage));
        }
    }
}

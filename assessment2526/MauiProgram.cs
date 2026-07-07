using assessment2526.Pages;
using assessment2526.Repositories;
using assessment2526.Services;
using assessment2526.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace assessment2526
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<INavigationService, NavigationService>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<IFeedbackService, FeedbackService>();
            builder.Services.AddSingleton<ITextToSpeechService, TextToSpeechService>();
            builder.Services.AddSingleton<IAppSettingsService, AppSettingsService>();
            builder.Services.AddSingleton<ILocationService, LocationService>();
            builder.Services.AddSingleton<ICameraService, CameraService>();
            builder.Services.AddSingleton<IAudioNoteService, AudioNoteService>();
            builder.Services.AddSingleton<IEntryRepository, EntryRepository>();

            builder.Services.AddTransient<EntryListViewModel>();
            builder.Services.AddTransient<EntryEditViewModel>();
            builder.Services.AddTransient<EntryDetailViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<EntryEditPage>();
            builder.Services.AddTransient<EntryDetailPage>();
            builder.Services.AddTransient<PhotoPreviewPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<SettingsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}

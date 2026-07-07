using assessment2526.Models;
using assessment2526.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace assessment2526.Services;

public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task GoToEntryEdit(TravelEntry? entry = null)
    {
        var navigation = GetNavigation();

        if (entry == null)
            return navigation.PushAsync(_serviceProvider.GetRequiredService<EntryEditPage>());

        var editPage = ActivatorUtilities.CreateInstance<EntryEditPage>(_serviceProvider, entry);
        return navigation.PushAsync(editPage);
    }

    public Task GoToEntryDetail(TravelEntry entry)
    {
        var navigation = GetNavigation();
        var detailPage = ActivatorUtilities.CreateInstance<EntryDetailPage>(_serviceProvider, entry);
        return navigation.PushAsync(detailPage);
    }

    public Task GoToPhotoPreview(string photoPath)
    {
        var navigation = GetNavigation();
        var previewPage = ActivatorUtilities.CreateInstance<PhotoPreviewPage>(_serviceProvider, photoPath);
        return navigation.PushAsync(previewPage);
    }

    public Task GoToSettings()
    {
        var navigation = GetNavigation();
        return navigation.PushAsync(_serviceProvider.GetRequiredService<SettingsPage>());
    }

    public Task GoBack()
    {
        return GetNavigation().PopAsync();
    }

    public Task GoToRoot()
    {
        return GetNavigation().PopToRootAsync();
    }

    private static INavigation GetNavigation()
    {
        return Application.Current?.Windows.FirstOrDefault()?.Page?.Navigation
               ?? throw new InvalidOperationException("Navigation is not available.");
    }
}

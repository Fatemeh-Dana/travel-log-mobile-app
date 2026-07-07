using assessment2526.Models;

namespace assessment2526.Services;

public interface INavigationService
{
    Task GoToEntryEdit(TravelEntry? entry = null);
    Task GoToEntryDetail(TravelEntry entry);
    Task GoToPhotoPreview(string photoPath);
    Task GoToSettings();
    Task GoBack();
    Task GoToRoot();
}

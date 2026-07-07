using System.Collections.ObjectModel;
using assessment2526.Models;

namespace assessment2526.Repositories;

public interface IEntryRepository
{
    Task InitializeAsync();
    ObservableCollection<TravelEntry> GetEntries();
    Task AddEntryAsync(TravelEntry entry);
    Task UpdateEntryAsync(TravelEntry entry);
    Task DeleteEntryAsync(TravelEntry entry);
}

using System.Collections.ObjectModel;
using assessment2526.Models;

namespace assessment2526.Services;

public static class EntryStore
{
    public static ObservableCollection<TravelEntry> Entries { get; } = new();
}

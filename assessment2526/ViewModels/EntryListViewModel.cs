using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows.Input;
using assessment2526.Models;
using assessment2526.Repositories;
using assessment2526.Services;

namespace assessment2526.ViewModels;

public class EntryListViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;
    private readonly IEntryRepository _entryRepository;
    private bool _isLoaded;

    public ObservableCollection<TravelEntry> Entries { get; }

    public ICommand AddEntryCommand { get; }
    public ICommand OpenEntryCommand { get; }
    public ICommand OpenSettingsCommand { get; }

    public int Count => Entries.Count;

    public EntryListViewModel(INavigationService navigationService, IEntryRepository entryRepository)
    {
        _navigationService = navigationService;
        _entryRepository = entryRepository;

        Entries = _entryRepository.GetEntries();

        AddEntryCommand = new Command(async () =>
        {
            await _navigationService.GoToEntryEdit();
        });

        OpenSettingsCommand = new Command(async () =>
        {
            await _navigationService.GoToSettings();
        });

        OpenEntryCommand = new Command<TravelEntry>(async (entry) =>
        {
            if (entry == null) return;
            await _navigationService.GoToEntryDetail(entry);
        });
        
       
        Entries.CollectionChanged += OnEntriesCollectionChanged;
        
        OnPropertyChanged(nameof(Count));
    }

    public async Task LoadAsync()
    {
        if (_isLoaded)
            return;

        await _entryRepository.InitializeAsync();
        _isLoaded = true;
        OnPropertyChanged(nameof(Count));
    }
    
    private void OnEntriesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(Count));
    }
}

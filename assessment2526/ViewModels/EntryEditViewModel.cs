using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Threading.Tasks;
using System.Windows.Input;
using assessment2526.Models;
using assessment2526.Repositories;
using assessment2526.Services;

namespace assessment2526.ViewModels;

public class EntryEditViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;
    private readonly IEntryRepository _entryRepository;
    private readonly ILocationService _locationService;
    private readonly ICameraService _cameraService;
    private readonly IAudioNoteService _audioNoteService;
    private TravelEntry? _existingEntry;
    private readonly IDialogService _dialogService;
    private readonly IFeedbackService _feedbackService;
    private readonly Command _useCurrentLocationCommand;
    public ObservableCollection<TravelPhoto> Photos { get; } = new();

    private string _title = string.Empty;
    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    private string _location = string.Empty;
    public string Location
    {
        get => _location;
        set => SetProperty(ref _location, value);
    }

    private DateTime _date = DateTime.Today;
    public DateTime Date
    {
        get => _date;
        set => SetProperty(ref _date, value);
    }

    private string _notes = string.Empty;
    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    private string _audioPath = string.Empty;
    public string AudioPath
    {
        get => _audioPath;
        set
        {
            if (!SetProperty(ref _audioPath, value)) return;
            OnPropertyChanged(nameof(HasAudio));
            OnPropertyChanged(nameof(CanRecord));
            OnPropertyChanged(nameof(RecordButtonText));
        }
    }

    private bool _isRecording;
    public bool IsRecording
    {
        get => _isRecording;
        set
        {
            if (!SetProperty(ref _isRecording, value)) return;
            OnPropertyChanged(nameof(CanRecord));
            OnPropertyChanged(nameof(RecordButtonText));
        }
    }

    public bool HasPhotos => Photos.Count > 0;
    public bool HasAudio => !string.IsNullOrWhiteSpace(AudioPath);
    public bool CanRecord => IsRecording || !HasAudio;
    public string RecordButtonText => IsRecording
        ? "Stop Recording"
        : HasAudio ? "Voice Note Added" : "Record Voice Note";

    public string PageTitle => _existingEntry == null ? "New Entry" : "Edit Entry";

    private bool _isGettingLocation;
    public bool IsGettingLocation
    {
        get => _isGettingLocation;
        set
        {
            if (!SetProperty(ref _isGettingLocation, value)) return;
            _useCurrentLocationCommand.ChangeCanExecute();
        }
    }

    public ICommand SaveCommand { get; }
    public ICommand UseCurrentLocationCommand { get; }
    public ICommand TakePhotoCommand { get; }
    public ICommand ChoosePhotoCommand { get; }
    public ICommand RemovePhotoCommand { get; }
    public ICommand OpenPhotoCommand { get; }
    public ICommand ToggleRecordingCommand { get; }
    public ICommand PlayAudioCommand { get; }
    public ICommand DeleteAudioCommand { get; }

    public EntryEditViewModel(
        INavigationService navigationService,
        IEntryRepository entryRepository,
        ILocationService locationService,
        ICameraService cameraService,
        IAudioNoteService audioNoteService,
        IDialogService dialogService,
        IFeedbackService feedbackService)
    {
        _navigationService = navigationService;
        _entryRepository = entryRepository;
        _locationService = locationService;
        _cameraService = cameraService;
        _audioNoteService = audioNoteService;
        _dialogService = dialogService;
        _feedbackService = feedbackService;

        SaveCommand = new Command(async () => await SaveAsync());
        _useCurrentLocationCommand = new Command(async () => await UseCurrentLocationAsync(), () => !IsGettingLocation);
        UseCurrentLocationCommand = _useCurrentLocationCommand;
        TakePhotoCommand = new Command(async () => await TakePhotoAsync());
        ChoosePhotoCommand = new Command(async () => await ChoosePhotoAsync());
        RemovePhotoCommand = new Command<TravelPhoto>(async photo => await RemovePhotoAsync(photo));
        OpenPhotoCommand = new Command<TravelPhoto>(async photo => await OpenPhotoAsync(photo));
        ToggleRecordingCommand = new Command(async () => await ToggleRecordingAsync());
        PlayAudioCommand = new Command(async () => await PlayAudioAsync());
        DeleteAudioCommand = new Command(async () => await DeleteAudioAsync());
        Photos.CollectionChanged += OnPhotosChanged;
    }

    public void LoadEntry(TravelEntry entry)
    {
        _existingEntry = entry;
        Title = entry.Title;
        Location = entry.Location;
        Date = entry.Date;
        Notes = entry.Notes;
        AudioPath = entry.AudioPath;
        Photos.Clear();
        foreach (var photo in entry.Photos)
            Photos.Add(new TravelPhoto { FilePath = photo.FilePath, AddedAt = photo.AddedAt });

        OnPropertyChanged(nameof(PageTitle));
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            await _dialogService.ShowAlert("Missing Title", "Please enter a title.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Location))
        {
            await _dialogService.ShowAlert("Missing Location", "Please enter a location or use current location.", "OK");
            return;
        }

        if (IsRecording)
        {
            try
            {
                AudioPath = await _audioNoteService.StopRecordingAsync();
                IsRecording = false;
            }
            catch (Exception ex)
            {
                IsRecording = false;
                await _dialogService.ShowAlert("Audio Error", ex.Message, "OK");
                return;
            }
        }

        if (_existingEntry != null)
        {
            _existingEntry.Title = Title;
            _existingEntry.Location = Location;
            _existingEntry.Date = Date;
            _existingEntry.Notes = Notes;
            _existingEntry.AudioPath = AudioPath;
            _existingEntry.Photos.Clear();
            foreach (var photo in Photos)
                _existingEntry.Photos.Add(new TravelPhoto { FilePath = photo.FilePath, AddedAt = photo.AddedAt });

            await _entryRepository.UpdateEntryAsync(_existingEntry);
        }
        else
        {
            await _entryRepository.AddEntryAsync(new TravelEntry
            {
                Title = Title,
                Location = Location,
                Date = Date,
                Notes = Notes,
                AudioPath = AudioPath,
                Photos = new ObservableCollection<TravelPhoto>(Photos.Select(photo =>
                    new TravelPhoto { FilePath = photo.FilePath, AddedAt = photo.AddedAt }))
            });
        }
        
        _feedbackService.Success();

        await _dialogService.ShowAlert(
            "Success",
            _existingEntry != null
                ? "Your travel entry has been updated successfully."
                : "Your travel entry has been created successfully.",
            "OK");

        await _navigationService.GoToRoot();
    }

    private async Task UseCurrentLocationAsync()
    {
        if (IsGettingLocation)
            return;

        try
        {
            IsGettingLocation = true;
            var currentLocation = await _locationService.GetCurrentLocationAsync();
            Location = currentLocation;
            _feedbackService.Success();
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlert(
                "Location Error",
                ex.Message,
                "OK");
        }
        finally
        {
            IsGettingLocation = false;
        }
    }

    private async Task TakePhotoAsync()
    {
        try
        {
            var photoPath = await _cameraService.CapturePhotoAsync(false);
            AddPhoto(photoPath);
            _feedbackService.Success();
        }
        catch (Exception ex)
        {
            var shouldUseGallery = await _dialogService.ShowConfirm(
                "Camera Error",
                $"{ex.Message}\n\nDo you want to choose a photo from gallery instead?",
                "Yes",
                "No");

            if (shouldUseGallery)
                await ChoosePhotoAsync();
        }
    }

    private async Task ChoosePhotoAsync()
    {
        try
        {
            var photoPath = await _cameraService.PickPhotoAsync();
            AddPhoto(photoPath);
            _feedbackService.Success();
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlert("Photo Error", ex.Message, "OK");
        }
    }

    private void AddPhoto(string photoPath)
    {
        if (string.IsNullOrWhiteSpace(photoPath))
            return;

        Photos.Add(new TravelPhoto
        {
            FilePath = photoPath,
            AddedAt = DateTime.UtcNow
        });
    }

    private void OnPhotosChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(HasPhotos));
    }

    private async Task RemovePhotoAsync(TravelPhoto? photo)
    {
        if (photo == null)
            return;

        var confirmed = await _dialogService.ShowConfirm(
            "Remove Photo",
            "Do you want to remove this photo?",
            "Remove",
            "Cancel");

        if (!confirmed)
            return;

        Photos.Remove(photo);
    }

    private async Task OpenPhotoAsync(TravelPhoto? photo)
    {
        if (photo == null || string.IsNullOrWhiteSpace(photo.FilePath))
            return;

        await _navigationService.GoToPhotoPreview(photo.FilePath);
    }

    private async Task ToggleRecordingAsync()
    {
        try
        {
            if (!IsRecording)
            {
                if (HasAudio)
                {
                    await _dialogService.ShowAlert(
                        "Voice Note Exists",
                        "This entry already has a voice note. You can play it, then save.",
                        "OK");
                    return;
                }

                await _audioNoteService.StartRecordingAsync();
                IsRecording = true;
                return;
            }

            AudioPath = await _audioNoteService.StopRecordingAsync();
            IsRecording = false;
            _feedbackService.Success();
        }
        catch (Exception ex)
        {
            IsRecording = false;
            await _dialogService.ShowAlert("Audio Error", ex.Message, "OK");
        }
    }

    private async Task PlayAudioAsync()
    {
        try
        {
            await _audioNoteService.PlayAsync(AudioPath);
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlert("Audio Error", ex.Message, "OK");
        }
    }

    private async Task DeleteAudioAsync()
    {
        if (!HasAudio)
            return;

        var confirmed = await _dialogService.ShowConfirm(
            "Delete Voice Note",
            "Do you want to remove the saved voice note?",
            "Delete",
            "Cancel");

        if (!confirmed)
            return;

        try
        {
            await _audioNoteService.StopPlaybackAsync();
            if (File.Exists(AudioPath))
                File.Delete(AudioPath);

            AudioPath = string.Empty;
            _feedbackService.Success();
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlert("Audio Error", ex.Message, "OK");
        }
    }

}

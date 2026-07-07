using System.Collections.Specialized;
using System.Windows.Input;
using assessment2526.Models;
using assessment2526.Repositories;
using assessment2526.Services;

namespace assessment2526.ViewModels;

public class EntryDetailViewModel : BaseViewModel
{
    private readonly INavigationService _navigationService;
    private readonly IEntryRepository _entryRepository;
    private readonly IDialogService _dialogService;
    private readonly IFeedbackService _feedbackService;
    private readonly ITextToSpeechService _textToSpeechService;
    private readonly IAudioNoteService _audioNoteService;

    private TravelEntry? _entry;
    public TravelEntry Entry => _entry!;
    public IReadOnlyList<TravelPhoto> Photos => Entry.Photos;
    public bool HasPhotos => Photos.Count > 0;
    public bool HasAudio => !string.IsNullOrWhiteSpace(Entry.AudioPath);

    public string PageTitle => Entry.Title;

    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SpeakEntryCommand { get; }
    public ICommand RemovePhotoCommand { get; }
    public ICommand OpenPhotoCommand { get; }
    public ICommand PlayAudioCommand { get; }
    public ICommand DeleteAudioCommand { get; }

    public EntryDetailViewModel(
        INavigationService navigationService,
        IEntryRepository entryRepository,
        IDialogService dialogService,
        IFeedbackService feedbackService,
        ITextToSpeechService textToSpeechService,
        IAudioNoteService audioNoteService)
    {
        _navigationService = navigationService;
        _entryRepository = entryRepository;
        _dialogService = dialogService;
        _feedbackService = feedbackService;
        _textToSpeechService = textToSpeechService;
        _audioNoteService = audioNoteService;

        EditCommand = new Command(async () =>
        {
            if (_entry == null) return;
            await _navigationService.GoToEntryEdit(Entry);
        });

        DeleteCommand = new Command(async () =>
        {
            if (_entry == null) return;
            var confirm = await _dialogService.ShowConfirm(
                "Delete Entry",
                "Are you sure you want to delete this entry?",
                "Delete",
                "Cancel");

            if (!confirm) return;

            await _entryRepository.DeleteEntryAsync(Entry);
            _feedbackService.Success();

            await _navigationService.GoBack();
        });

        SpeakEntryCommand = new Command(async () =>
        {
            if (_entry == null) return;

            var textToRead = BuildSpeechText(_entry);
            if (string.IsNullOrWhiteSpace(textToRead))
            {
                await _dialogService.ShowAlert("Nothing to read", "Add notes or details first.", "OK");
                return;
            }

            await _textToSpeechService.SpeakAsync(textToRead);
        });

        RemovePhotoCommand = new Command<TravelPhoto>(async photo => await RemovePhotoAsync(photo));
        OpenPhotoCommand = new Command<TravelPhoto>(async photo => await OpenPhotoAsync(photo));
        PlayAudioCommand = new Command(async () => await PlayAudioAsync());
        DeleteAudioCommand = new Command(async () => await DeleteAudioAsync());
    }

    public void SetEntry(TravelEntry entry)
    {
        if (_entry != null)
            _entry.Photos.CollectionChanged -= OnPhotosChanged;

        _entry = entry;
        _entry.Photos.CollectionChanged += OnPhotosChanged;
        OnPropertyChanged(nameof(Entry));
        OnPropertyChanged(nameof(Photos));
        OnPropertyChanged(nameof(HasPhotos));
        OnPropertyChanged(nameof(HasAudio));
        OnPropertyChanged(nameof(PageTitle));
    }

    private static string BuildSpeechText(TravelEntry entry)
    {
        var parts = new[]
        {
            string.IsNullOrWhiteSpace(entry.Title) ? null : $"Title: {entry.Title}.",
            string.IsNullOrWhiteSpace(entry.Location) ? null : $"Location: {entry.Location}.",
            $"Date: {entry.Date:dd MMMM yyyy}.",
            string.IsNullOrWhiteSpace(entry.Notes) ? null : $"Notes: {entry.Notes}"
        };

        return string.Join(" ", parts.Where(part => !string.IsNullOrWhiteSpace(part)));
    }

    private async Task RemovePhotoAsync(TravelPhoto? photo)
    {
        if (_entry == null || photo == null)
            return;

        var confirmed = await _dialogService.ShowConfirm(
            "Remove Photo",
            "Do you want to remove this photo?",
            "Remove",
            "Cancel");

        if (!confirmed)
            return;

        if (!_entry.Photos.Remove(photo))
            return;

        await _entryRepository.UpdateEntryAsync(_entry);
        OnPropertyChanged(nameof(HasPhotos));
    }

    private void OnPhotosChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(HasPhotos));
    }

    private async Task OpenPhotoAsync(TravelPhoto? photo)
    {
        if (photo == null || string.IsNullOrWhiteSpace(photo.FilePath))
            return;

        await _navigationService.GoToPhotoPreview(photo.FilePath);
    }

    private async Task PlayAudioAsync()
    {
        if (_entry == null || string.IsNullOrWhiteSpace(_entry.AudioPath))
            return;

        try
        {
            await _audioNoteService.PlayAsync(_entry.AudioPath);
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlert("Audio Error", ex.Message, "OK");
        }
    }

    private async Task DeleteAudioAsync()
    {
        if (_entry == null || string.IsNullOrWhiteSpace(_entry.AudioPath))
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
            if (File.Exists(_entry.AudioPath))
                File.Delete(_entry.AudioPath);

            _entry.AudioPath = string.Empty;
            await _entryRepository.UpdateEntryAsync(_entry);
            OnPropertyChanged(nameof(HasAudio));
            _feedbackService.Success();
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlert("Audio Error", ex.Message, "OK");
        }
    }

}

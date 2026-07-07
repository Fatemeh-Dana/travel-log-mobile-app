using System.Collections.ObjectModel;
using System.Text.Json;
using assessment2526.Models;
using SQLite;

namespace assessment2526.Repositories;

public class EntryRepository : IEntryRepository
{
    private readonly SQLiteAsyncConnection _database;
    private readonly ObservableCollection<TravelEntry> _entries;
    private bool _isInitialized;

    public EntryRepository()
    {
        var dataDirectory = Path.Combine(FileSystem.AppDataDirectory, "Data");
        Directory.CreateDirectory(dataDirectory);

        var databasePath = Path.Combine(dataDirectory, "entries.db3");
        _database = new SQLiteAsyncConnection(databasePath);
        _entries = new ObservableCollection<TravelEntry>();
    }

    public async Task InitializeAsync()
    {
        if (_isInitialized)
            return;

        await _database.CreateTableAsync<TravelEntryRecord>();

        var savedEntries = await _database.Table<TravelEntryRecord>()
            .OrderByDescending(entry => entry.Date)
            .ToListAsync();

        _entries.Clear();
        foreach (var entry in savedEntries.Select(MapToModel))
            _entries.Add(entry);

        _isInitialized = true;
    }

    public ObservableCollection<TravelEntry> GetEntries()
    {
        return _entries;
    }

    public async Task AddEntryAsync(TravelEntry entry)
    {
        await InitializeAsync();

        var record = MapToRecord(entry);
        await _database.InsertAsync(record);
        entry.Id = record.Id;
        _entries.Insert(0, entry);
    }

    public async Task UpdateEntryAsync(TravelEntry entry)
    {
        await InitializeAsync();

        if (entry.Id == 0)
        {
            await AddEntryAsync(entry);
            return;
        }

        await _database.UpdateAsync(MapToRecord(entry));

        var index = _entries.IndexOf(entry);
        if (index < 0)
            return;

        _entries.RemoveAt(index);

        var newIndex = FindInsertIndex(entry);
        _entries.Insert(newIndex, entry);
    }

    public async Task DeleteEntryAsync(TravelEntry entry)
    {
        await InitializeAsync();

        if (entry.Id != 0)
            await _database.DeleteAsync<TravelEntryRecord>(entry.Id);

        _entries.Remove(entry);
    }

    private int FindInsertIndex(TravelEntry entry)
    {
        for (var i = 0; i < _entries.Count; i++)
        {
            if (entry.Date >= _entries[i].Date)
                return i;
        }

        return _entries.Count;
    }

    private static TravelEntry MapToModel(TravelEntryRecord record)
    {
        return new TravelEntry
        {
            Id = record.Id,
            Title = record.Title,
            Location = record.Location,
            Date = record.Date,
            Notes = record.Notes,
            AudioPath = record.AudioPath,
            Photos = DeserializePhotos(record.PhotosJson)
        };
    }

    private static TravelEntryRecord MapToRecord(TravelEntry entry)
    {
        return new TravelEntryRecord
        {
            Id = entry.Id,
            Title = entry.Title,
            Location = entry.Location,
            Date = entry.Date,
            Notes = entry.Notes,
            AudioPath = entry.AudioPath,
            PhotosJson = JsonSerializer.Serialize(entry.Photos)
        };
    }

    private static ObservableCollection<TravelPhoto> DeserializePhotos(string? photosJson)
    {
        if (string.IsNullOrWhiteSpace(photosJson))
            return new ObservableCollection<TravelPhoto>();

        var photos = JsonSerializer.Deserialize<List<TravelPhoto>>(photosJson) ?? new List<TravelPhoto>();
        return new ObservableCollection<TravelPhoto>(photos);
    }

    private class TravelEntryRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string AudioPath { get; set; } = string.Empty;
        public string PhotosJson { get; set; } = string.Empty;
    }
}

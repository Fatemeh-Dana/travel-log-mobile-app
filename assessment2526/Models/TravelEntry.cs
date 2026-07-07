using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace assessment2526.Models
{
    public class TravelEntry
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Today;
        public string Notes { get; set; } = string.Empty;
        public string AudioPath { get; set; } = string.Empty;
        public ObservableCollection<TravelPhoto> Photos { get; set; } = new();
        public string ThumbnailPath => Photos.FirstOrDefault()?.FilePath ?? string.Empty;
        public bool HasThumbnail => !string.IsNullOrWhiteSpace(ThumbnailPath);
    }
}

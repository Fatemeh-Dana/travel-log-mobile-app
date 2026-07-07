using assessment2526.Models;
using assessment2526.ViewModels;

namespace assessment2526.Pages;

public partial class EntryDetailPage : ContentPage
{
    public EntryDetailPage(EntryDetailViewModel viewModel, TravelEntry entry)
    {
        InitializeComponent();
        viewModel.SetEntry(entry);
        BindingContext = viewModel;
    }
}

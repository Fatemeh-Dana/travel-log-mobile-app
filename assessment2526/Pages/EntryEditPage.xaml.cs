using assessment2526.Models;
using assessment2526.ViewModels;

namespace assessment2526.Pages;

public partial class EntryEditPage : ContentPage
{
    public EntryEditPage(EntryEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public EntryEditPage(EntryEditViewModel viewModel, TravelEntry entry)
    {
        InitializeComponent();
        viewModel.LoadEntry(entry);
        BindingContext = viewModel;
    }
}

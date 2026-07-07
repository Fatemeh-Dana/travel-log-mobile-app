using assessment2526.ViewModels;

namespace assessment2526;

public partial class MainPage : ContentPage
{
    private readonly EntryListViewModel _viewModel;

    public MainPage(EntryListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}

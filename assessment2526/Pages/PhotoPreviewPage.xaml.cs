namespace assessment2526.Pages;

public partial class PhotoPreviewPage : ContentPage
{
    public string PhotoPath { get; }

    public PhotoPreviewPage(string photoPath)
    {
        InitializeComponent();
        PhotoPath = photoPath;
        BindingContext = this;
    }

    private async void OnCloseClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

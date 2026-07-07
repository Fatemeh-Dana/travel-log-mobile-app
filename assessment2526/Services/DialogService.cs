namespace assessment2526.Services;

public class DialogService : IDialogService
{
    public Task ShowAlert(string title, string message, string cancel)
        => GetCurrentPage().DisplayAlert(title, message, cancel);

    public Task<bool> ShowConfirm(string title, string message, string accept, string cancel)
        => GetCurrentPage().DisplayAlert(title, message, accept, cancel);

    private static Page GetCurrentPage()
    {
        return Application.Current?.Windows.FirstOrDefault()?.Page
               ?? throw new InvalidOperationException("Current page is not available.");
    }
}

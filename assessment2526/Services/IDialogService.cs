namespace assessment2526.Services;

public interface IDialogService
{
    Task ShowAlert(string title, string message, string cancel);
    Task<bool> ShowConfirm(string title, string message, string accept, string cancel);
}

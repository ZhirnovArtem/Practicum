namespace Mobile.Models;

public sealed class MauiMessageBox : IMessageBox
{
    public Task ShowAsync(string title, string message)
    {
        var page = Application.Current?.Windows.Count > 0
            ? Application.Current.Windows[0].Page
            : null;
        return page is null
            ? Task.CompletedTask
            : page.DisplayAlert(title, message, "OK");
    }
}
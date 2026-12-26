namespace Mobile.Models;

public interface IMessageBox
{
    Task ShowAsync(string title, string message);
}
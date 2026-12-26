namespace Mobile.Models;

public interface IFileSelector
{
    Task<string> PickTextAsync();
}
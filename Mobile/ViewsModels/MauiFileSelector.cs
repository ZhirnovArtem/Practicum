namespace Mobile.Models;

public sealed class MauiFileSelector : IFileSelector
{
    public async Task<string?> PickTextAsync()
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Выберите файл с графом"
        });
        if (result == null) return null;

        using var stream = await result.OpenReadAsync();
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }
}
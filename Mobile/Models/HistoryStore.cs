using System.Text.Json;

namespace Mobile.Models;

public sealed class HistoryStore
{
    private const int MaxItems = 100;
    private readonly string _filePath;

    public HistoryStore(string filePath)
    {
        _filePath = filePath;
    }

    public async Task<List<HistoryItem>> LoadAsync()
    {
        if (!File.Exists(_filePath)) return new List<HistoryItem>();
        string json = await File.ReadAllTextAsync(_filePath);
        try
        {
            return JsonSerializer.Deserialize<List<HistoryItem>>(json)
                   ?? new List<HistoryItem>();
        }
        catch
        {
            return new List<HistoryItem>();
        }
    }

    public async Task SaveAsync(List<HistoryItem> items)
    {
        string json = JsonSerializer.Serialize(items,
            new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task AddAsync(HistoryItem item)
    {
        var items = await LoadAsync();
        items.Insert(0, item);
        if (items.Count > MaxItems)
            items.RemoveRange(MaxItems, items.Count - MaxItems);
        await SaveAsync(items);
    }
}
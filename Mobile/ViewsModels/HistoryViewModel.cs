using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mobile.Models;

namespace Mobile.ViewModels;

public partial class HistoryViewModel : ObservableObject
{
    private readonly HistoryStore _history;

    public ObservableCollection<HistoryItem> Items { get; } = new();

    [ObservableProperty] private bool _isBusy;

    public HistoryViewModel(HistoryStore history)
    {
        _history = history;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        IsBusy = true;
        try
        {
            var list = await _history.LoadAsync();
            Items.Clear();
            foreach (var item in list) Items.Add(item);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
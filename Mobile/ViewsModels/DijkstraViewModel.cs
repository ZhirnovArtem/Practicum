using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dijkstra;
using Mobile.Models;

namespace Mobile.ViewModels;

public partial class DijkstraViewModel : ObservableObject
{
    private readonly IMessageBox _messages;
    private readonly IFileSelector _fileSelector;
    private readonly HistoryStore _history;

    [ObservableProperty] private string _input = "5 6 1 5\n1 2 4\n1 3 1\n3 2 2\n2 5 4\n3 4 7\n4 5 1";
    [ObservableProperty] private string _distanceText = "";
    [ObservableProperty] private string _pathText = "";
    [ObservableProperty] private string _allText = "";
    [ObservableProperty] private string _errorText = "";
    [ObservableProperty] private bool _isBusy;

    public DijkstraViewModel(IMessageBox messages, IFileSelector fileSelector, HistoryStore history)
    {
        _messages = messages;
        _fileSelector = fileSelector;
        _history = history;
    }

    private bool CanRun() => !IsBusy;

    partial void OnIsBusyChanged(bool value) => RunCommand.NotifyCanExecuteChanged();

    [RelayCommand(CanExecute = nameof(CanRun))]
    private async Task RunAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorText = "";
        DistanceText = "";
        PathText = "";
        AllText = "";

        try
        {
            var result = await Task.Run(() => Execute(Input));
            DistanceText = result.distance;
            PathText = result.path;
            AllText = result.all;

            await _history.AddAsync(new HistoryItem(Input, DistanceText, PathText, DateTime.Now));
        }
        catch (DijException ex)
        {
            ErrorText = ex.Message;
        }
        catch (FormatException ex)
        {
            ErrorText = ex.Message;
        }
        catch (Exception ex)
        {
            await _messages.ShowAsync("Ошибка", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task PickFileAsync()
    {
        try
        {
            string? text = await _fileSelector.PickTextAsync();
            if (text == null) return;
            Input = text;
        }
        catch (Exception ex)
        {
            await _messages.ShowAsync("Ошибка", ex.Message);
        }
    }

    private (string distance, string path, string all) Execute(string text)
    {
        var parsed = GraphParser.Parse(text);

        using var g = new DijGraph();
        g.Init(parsed.N);
        foreach (var (u, v, w) in parsed.Edges)
            g.AddEdge(u - 1, v - 1, w);

        long[] dist = new long[parsed.N];
        int[] prev = new int[parsed.N];
        int[] pathBuf = new int[parsed.N];

        if (DijkstraCore.Run(g, parsed.S - 1, dist, prev) != DijStatus.Ok)
            throw new DijException("memory allocation failed");

        string distance;
        string path;

        if (dist[parsed.T - 1] == DijkstraCore.Inf)
        {
            distance = "distance: INF";
            path = "path: -";
        }
        else
        {
            int len = DijkstraCore.Path(prev, parsed.N, parsed.S - 1, parsed.T - 1, pathBuf);
            distance = $"distance: {dist[parsed.T - 1]}";
            if (len <= 0)
                path = "path: -";
            else
            {
                var parts = new string[len];
                for (int i = 0; i < len; i++) parts[i] = (pathBuf[i] + 1).ToString();
                path = "path: " + string.Join(" ", parts);
            }
        }

        var allParts = new string[parsed.N];
        for (int i = 0; i < parsed.N; i++)
            allParts[i] = dist[i] == DijkstraCore.Inf ? "INF" : dist[i].ToString();
        string all = "all: " + string.Join(" ", allParts);

        return (distance, path, all);
    }
}
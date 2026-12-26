using CommunityToolkit.Mvvm.ComponentModel;

namespace Mobile.ViewModels;

public partial class AboutViewModel : ObservableObject
{
    public string Title => "Кратчайший путь (Дейкстра)";
    public string Version => "1.0";
    public string Description => "Приложение поверх модуля PartA.Core: алгоритм Дейкстры O(n²) без кучи.";
}
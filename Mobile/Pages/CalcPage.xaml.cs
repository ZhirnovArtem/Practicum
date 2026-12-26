using Mobile.ViewModels;

namespace Mobile.Pages;

public partial class CalcPage : ContentPage
{
    public CalcPage(DijkstraViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
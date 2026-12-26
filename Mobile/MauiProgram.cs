using Microsoft.Extensions.Logging;
using Mobile.Models;
using Mobile.Pages;
using Mobile.ViewModels;

namespace Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<IMessageBox, MauiMessageBox>();
        builder.Services.AddSingleton<IFileSelector, MauiFileSelector>();
        builder.Services.AddSingleton(_ =>
            new HistoryStore(Path.Combine(FileSystem.AppDataDirectory, "history.json")));

        builder.Services.AddTransient<DijkstraViewModel>();
        builder.Services.AddTransient<HistoryViewModel>();
        builder.Services.AddTransient<AboutViewModel>();

        builder.Services.AddTransient<CalcPage>();
        builder.Services.AddTransient<HistoryPage>();
        builder.Services.AddTransient<AboutPage>();

        return builder.Build();
    }
}
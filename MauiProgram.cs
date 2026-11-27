using IBGEDataInsights.Services;
using IBGEDataInsights.Views;
using Microsoft.Extensions.Logging;

namespace IBGEDataInsights;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder.UseMauiApp<App>();

        builder.Services.AddSingleton(new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        });
        builder.Services.AddSingleton<IbgeService>();
        builder.Services.AddSingleton<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

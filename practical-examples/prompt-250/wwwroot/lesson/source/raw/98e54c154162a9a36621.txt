using Microsoft.Extensions.DependencyInjection;

namespace Example;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var b = MauiApp.CreateBuilder();
        b.UseMauiApp<App>();
        b.Services.AddMauiBlazorWebView();
        b.Services.AddSingleton<INativeActions, MauiActions>();
        b.Services.AddSingleton<FieldNotes>();
        b.Services.AddSingleton<ISyncService, SyncService>();
        return b.Build();
    }
}

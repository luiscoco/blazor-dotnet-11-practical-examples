using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Components.WebView.Wpf;

namespace Example;
public partial class MainWindow : System.Windows.Window
{
    private readonly ServiceProvider services;
    public MainWindow()
    {
        InitializeComponent();
        var s = new ServiceCollection();
        s.AddWpfBlazorWebView();
        s.AddSingleton<INativeActions, DesktopActions>();
        s.AddSingleton<FieldNotes>();
        services = s.BuildServiceProvider();
        var view = new BlazorWebView
        {
            HostPage = "wwwroot/index.html",
            Services = services
        };
        view.RootComponents.Add(new RootComponent { Selector = "#app", ComponentType = typeof(Components.NativeHome) });
        view.RootComponents.Add(new RootComponent { Selector = "#lesson-guide", ComponentType = typeof(Course.Learning.LessonGuide) });
        Host.Children.Add(view);
        Closed += (_, _) => services.Dispose();
    }
}

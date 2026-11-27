using Example;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;

namespace Example;
public static class Program
{
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        var s = new ServiceCollection();
        s.AddWindowsFormsBlazorWebView();
        s.AddSingleton<INativeActions, DesktopActions>();
        s.AddSingleton<FieldNotes>();
        using var services = s.BuildServiceProvider();
        using var form = new Form
        {
            Text = "Workshop field notes",
            Width = 1050,
            Height = 750
        };
        var view = new BlazorWebView
        {
            Dock = DockStyle.Fill,
            HostPage = "wwwroot/index.html",
            Services = services
        };
        view.RootComponents.Add<Components.NativeHome>("#app");
        view.RootComponents.Add<Course.Learning.LessonGuide>("#lesson-guide");
        form.Controls.Add(view);
        Application.Run(form);
    }
}

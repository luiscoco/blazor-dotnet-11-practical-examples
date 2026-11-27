using Microsoft.AspNetCore.Components.WebView.Maui;

namespace Example;
public class MainPage : ContentPage
{
    public MainPage()
    {
        var view = new BlazorWebView
        {
            HostPage = "wwwroot/index.html"
        };
        view.RootComponents.Add(new RootComponent { Selector = "#app", ComponentType = typeof(Components.NativeHome) });
        view.RootComponents.Add(new RootComponent { Selector = "#lesson-guide", ComponentType = typeof(Course.Learning.LessonGuide) });
        Content = view;
    }
}

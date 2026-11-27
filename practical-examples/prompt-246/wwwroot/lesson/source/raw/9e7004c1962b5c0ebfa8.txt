namespace Example;
public class App : Application
{
    protected override Window CreateWindow(IActivationState? state) => new(new MainPage());
}

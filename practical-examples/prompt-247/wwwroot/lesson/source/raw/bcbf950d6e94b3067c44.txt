namespace Example;
public interface INativeActions
{
    string Device { get; }

    Task<string> Copy(string text);
    Task<string> Pick();
    Task<string> Locate();
}
